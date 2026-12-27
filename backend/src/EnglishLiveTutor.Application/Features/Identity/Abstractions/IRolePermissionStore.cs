using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity.Abstractions;

public interface IRolePermissionStore
{
    Task<IReadOnlyList<RoleSummary>> ListRolesAsync(CancellationToken ct);
    Task<IReadOnlyList<string>> ListPermissionsAsync(CancellationToken ct);
    Task<bool> RoleExistsAsync(string name, CancellationToken ct);
    Task<bool> PermissionExistsAsync(string code, CancellationToken ct);
    Task<bool> CreateRoleAsync(RoleEntity role, CancellationToken ct);
    Task<bool> DeleteRoleAsync(string name, CancellationToken ct);
    Task<bool> CreatePermissionAsync(PermissionEntity permission, CancellationToken ct);
    Task<bool> DeletePermissionAsync(string code, CancellationToken ct);
    Task<bool> SetRolePermissionAsync(string roleName, string permissionCode, bool grant, CancellationToken ct);
}
