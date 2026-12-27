using EnglishLiveTutor.Application.Features.Identity;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;
using EnglishLiveTutor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnglishLiveTutor.Infrastructure.Identity.Persistence;

public sealed class RolePermissionStore : IRolePermissionStore
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly TimeProvider _clock;

    public RolePermissionStore(IDbContextFactory<AppDbContext> factory, TimeProvider clock)
    {
        _factory = factory;
        _clock = clock;
    }

    public async Task<IReadOnlyList<RoleSummary>> ListRolesAsync(CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var roles = await db.Roles.AsNoTracking().OrderBy(x => x.Name).ToArrayAsync(ct);
        var mappings = await (from rp in db.RolePermissions
                              join p in db.Permissions on rp.PermissionId equals p.Id
                              select new { rp.RoleId, p.Code }).ToArrayAsync(ct);

        return roles.Select(x => new RoleSummary(
            x.Id,
            x.Name,
            x.Description,
            mappings.Where(y => y.RoleId == x.Id).Select(y => y.Code).ToArray())).ToArray();
    }

    public async Task<IReadOnlyList<string>> ListPermissionsAsync(CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Permissions.OrderBy(x => x.Code).Select(x => x.Code).ToArrayAsync(ct);
    }

    public async Task<bool> RoleExistsAsync(string name, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Roles.AnyAsync(x => x.Name == name.Trim(), ct);
    }

    public async Task<bool> PermissionExistsAsync(string code, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Permissions.AnyAsync(x => x.Code == code.Trim().ToLowerInvariant(), ct);
    }

    public async Task<bool> CreateRoleAsync(RoleEntity role, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        if (await db.Roles.AnyAsync(x => x.Name == role.Name, ct))
            return false;

        db.Roles.Add(role);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteRoleAsync(string name, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var role = await db.Roles.SingleOrDefaultAsync(x => x.Name == name.Trim(), ct);
        if (role is null) return false;

        role.SoftDelete(_clock.GetUtcNow(), "system");
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CreatePermissionAsync(PermissionEntity permission, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        if (await db.Permissions.AnyAsync(x => x.Code == permission.Code, ct))
            return false;

        db.Permissions.Add(permission);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeletePermissionAsync(string code, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var permission = await db.Permissions.SingleOrDefaultAsync(x => x.Code == code.Trim().ToLowerInvariant(), ct);
        if (permission is null) return false;

        permission.SoftDelete(_clock.GetUtcNow(), "system");
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SetRolePermissionAsync(string roleName, string permissionCode, bool grant, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        var role = await db.Roles.SingleOrDefaultAsync(x => x.Name == roleName.Trim(), ct);
        var permission = await db.Permissions.SingleOrDefaultAsync(x => x.Code == permissionCode.Trim().ToLowerInvariant(), ct);

        if (role is null || permission is null) return false;

        var link = await db.RolePermissions.SingleOrDefaultAsync(x => x.RoleId == role.Id && x.PermissionId == permission.Id, ct);
        if (grant && link is null)
        {
            db.RolePermissions.Add(new RolePermissionEntity(role.Id, permission.Id));
        }

        if (!grant && link is not null)
        {
            db.RolePermissions.Remove(link);
        }

        await db.SaveChangesAsync(ct);
        return true;
    }
}
