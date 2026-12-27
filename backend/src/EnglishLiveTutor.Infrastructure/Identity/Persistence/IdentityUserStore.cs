using System.Data;
using EnglishLiveTutor.Application.Features.Identity;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;
using EnglishLiveTutor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnglishLiveTutor.Infrastructure.Identity.Persistence;

public sealed class IdentityUserStore : IIdentityUserStore
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly TimeProvider _clock;

    public IdentityUserStore(IDbContextFactory<AppDbContext> factory, TimeProvider clock)
    {
        _factory = factory;
        _clock = clock;
    }

    private static async Task<IdentityPrincipal?> Principal(AppDbContext db, Guid id, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.IsEnabled, ct);
        if (user is null) return null;

        var roles = await (from ur in db.UserRoles
                           join r in db.Roles on ur.RoleId equals r.Id
                           where ur.UserId == id && !r.IsDeleted
                           select r.Name).Distinct().ToArrayAsync(ct);

        var permissions = await (from ur in db.UserRoles
                                 join r in db.Roles on ur.RoleId equals r.Id
                                 join rp in db.RolePermissions on r.Id equals rp.RoleId
                                 join p in db.Permissions on rp.PermissionId equals p.Id
                                 where ur.UserId == id && !r.IsDeleted && !p.IsDeleted
                                 select p.Code).Distinct().ToArrayAsync(ct);

        return new IdentityPrincipal(user.Id, user.Email, user.DisplayName, roles, permissions);
    }

    public async Task<IdentityPrincipal?> GetPrincipalByIdAsync(Guid id, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await Principal(db, id, ct);
    }

    public async Task<UserEntity?> FindByEmailAsync(string email, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var normalized = UserEntity.NormalizeEmail(email);
        return await db.Users.SingleOrDefaultAsync(x => x.NormalizedEmail == normalized, ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var normalized = UserEntity.NormalizeEmail(email);
        return await db.Users.AnyAsync(x => x.NormalizedEmail == normalized, ct);
    }

    public async Task<IdentityPrincipal> CreateUserWithRoleAsync(UserEntity user, string? roleName, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        db.Users.Add(user);

        var student = await db.Roles.SingleAsync(x => x.Name == IdentityConstants.StudentRole, ct);
        db.UserRoles.Add(new UserRoleEntity(user.Id, student.Id));

        if (!string.IsNullOrWhiteSpace(roleName) &&
            !string.Equals(roleName.Trim(), IdentityConstants.StudentRole, StringComparison.OrdinalIgnoreCase))
        {
            var role = await db.Roles.SingleAsync(x => x.Name == roleName.Trim(), ct);
            db.UserRoles.Add(new UserRoleEntity(user.Id, role.Id));
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var principal = await Principal(db, user.Id, ct);
        return principal ?? throw new InvalidOperationException("Failed to construct principal for created user.");
    }

    public async Task<bool> SetUserEnabledAsync(Guid userId, bool enabled, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(
            enabled ? IsolationLevel.ReadCommitted : IsolationLevel.Serializable, ct);

        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        if (!enabled && await IsLastActiveAdminAsync(db, userId, ct))
            throw new InvalidOperationException("Cannot disable the last active administrator.");

        user.SetEnabled(enabled);

        if (!enabled)
        {
            var now = _clock.GetUtcNow();
            await db.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), ct);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    public async Task<bool> SetUserRoleAsync(Guid userId, string roleName, bool assign, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var isRemovingAdmin = !assign && string.Equals(roleName.Trim(), IdentityConstants.AdminRole, StringComparison.OrdinalIgnoreCase);

        await using var transaction = await db.Database.BeginTransactionAsync(
            isRemovingAdmin ? IsolationLevel.Serializable : IsolationLevel.ReadCommitted, ct);

        if (!await db.Users.AnyAsync(x => x.Id == userId, ct)) return false;

        var target = await db.Roles.SingleOrDefaultAsync(x => x.Name == roleName.Trim(), ct);
        if (target is null) return false;

        var membership = await db.UserRoles.SingleOrDefaultAsync(x => x.UserId == userId && x.RoleId == target.Id, ct);

        if (assign && membership is null)
        {
            db.UserRoles.Add(new UserRoleEntity(userId, target.Id));
        }

        if (!assign && target.Name == IdentityConstants.AdminRole && await IsLastActiveAdminAsync(db, userId, ct))
        {
            throw new InvalidOperationException("Cannot remove the last active administrator.");
        }

        if (!assign && membership is not null)
        {
            db.UserRoles.Remove(membership);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<IdentityUserSummary>> ListUsersAsync(CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var users = await db.Users.AsNoTracking().OrderBy(x => x.Email).ToArrayAsync(ct);
        var memberships = await (from ur in db.UserRoles
                                 join r in db.Roles on ur.RoleId equals r.Id
                                 select new { ur.UserId, r.Name }).ToArrayAsync(ct);

        return users.Select(x => new IdentityUserSummary(
            x.Id,
            x.Email,
            x.DisplayName,
            x.IsEnabled,
            memberships.Where(y => y.UserId == x.Id).Select(y => y.Name).ToArray())).ToArray();
    }

    private static async Task<bool> IsLastActiveAdminAsync(AppDbContext db, Guid userId, CancellationToken ct)
    {
        var adminRole = await db.Roles.SingleOrDefaultAsync(x => x.Name == IdentityConstants.AdminRole, ct);
        if (adminRole is null || !await db.UserRoles.AnyAsync(x => x.UserId == userId && x.RoleId == adminRole.Id, ct))
            return false;

        var adminUsers = await (from membership in db.UserRoles
                                join u in db.Users on membership.UserId equals u.Id
                                where membership.RoleId == adminRole.Id && u.IsEnabled
                                select membership.UserId).Distinct().CountAsync(ct);

        return adminUsers <= 1;
    }
}
