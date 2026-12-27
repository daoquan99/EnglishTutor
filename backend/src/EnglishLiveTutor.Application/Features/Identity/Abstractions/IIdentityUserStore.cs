using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity.Abstractions;

public interface IIdentityUserStore
{
    Task<IdentityPrincipal?> GetPrincipalByIdAsync(Guid id, CancellationToken ct);
    Task<UserEntity?> FindByEmailAsync(string email, CancellationToken ct);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct);
    Task<IdentityPrincipal> CreateUserWithRoleAsync(UserEntity user, string? roleName, CancellationToken ct);
    Task<bool> SetUserEnabledAsync(Guid userId, bool enabled, CancellationToken ct);
    Task<bool> SetUserRoleAsync(Guid userId, string roleName, bool assign, CancellationToken ct);
    Task<IReadOnlyList<IdentityUserSummary>> ListUsersAsync(CancellationToken ct);
}
