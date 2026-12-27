using System.Security.Cryptography;
using System.Text;
using EnglishLiveTutor.Application.Features.Identity;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;
using EnglishLiveTutor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnglishLiveTutor.Infrastructure.Identity.Persistence;

public sealed class RefreshTokenStore : IRefreshTokenStore
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly TimeProvider _clock;

    public RefreshTokenStore(IDbContextFactory<AppDbContext> factory, TimeProvider clock)
    {
        _factory = factory;
        _clock = clock;
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Generate() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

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

    public async Task<(string RefreshToken, DateTimeOffset ExpiresAt)> CreateRefreshTokenAsync(Guid userId, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        if (!await db.Users.AnyAsync(x => x.Id == userId && x.IsEnabled, ct))
            throw new InvalidOperationException("Account is disabled or missing.");

        var token = Generate();
        var expires = _clock.GetUtcNow().AddDays(14);

        db.RefreshTokens.Add(new RefreshTokenEntity(userId, Hash(token), expires));
        await db.SaveChangesAsync(ct);

        return (token, expires);
    }

    public async Task<(IdentityPrincipal User, string RefreshToken, DateTimeOffset ExpiresAt)?> RotateRefreshTokenAsync(
        string presentedToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(presentedToken) || presentedToken.Length > 512)
            return null;

        await using var db = await _factory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var old = await db.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == Hash(presentedToken), ct);
        if (old is null) return null;

        var now = _clock.GetUtcNow();

        // Reuse detection: If presented token was already revoked, revoke all active tokens for this user
        if (old.RevokedAt is not null)
        {
            await db.RefreshTokens
                .Where(x => x.UserId == old.UserId && x.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), ct);
            await transaction.CommitAsync(ct);
            return null;
        }

        if (old.ExpiresAt <= now) return null;

        var principal = await Principal(db, old.UserId, ct);
        if (principal is null) return null;

        var token = Generate();
        var expires = now.AddDays(14);
        var next = new RefreshTokenEntity(old.UserId, Hash(token), expires);

        // Conditional CAS update on old token
        var updated = await db.RefreshTokens
            .Where(x => x.Id == old.Id && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now)
                .SetProperty(x => x.ReplacedByTokenId, next.Id), ct);

        if (updated != 1) return null;

        db.RefreshTokens.Add(next);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return (principal, token, expires);
    }

    public async Task RevokeRefreshTokenAsync(string presentedToken, Guid? expectedUserId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(presentedToken) || presentedToken.Length > 512) return;

        await using var db = await _factory.CreateDbContextAsync(ct);
        var query = db.RefreshTokens.Where(x => x.TokenHash == Hash(presentedToken) && x.RevokedAt == null);
        if (expectedUserId.HasValue) query = query.Where(x => x.UserId == expectedUserId.Value);

        await query.ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, _clock.GetUtcNow()), ct);
    }
}
