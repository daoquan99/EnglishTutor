using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record AdminCreateUserCommand(
    string Email,
    string DisplayName,
    string Password,
    string? Role) : ICommand<IdentityResult<IdentityPrincipal>>;

public sealed class AdminCreateUserCommandHandler : ICommandHandler<AdminCreateUserCommand, IdentityResult<IdentityPrincipal>>
{
    private readonly IIdentityUserStore _userStore;
    private readonly IRolePermissionStore _roleStore;
    private readonly IPasswordHasherAdapter _hasher;

    public AdminCreateUserCommandHandler(
        IIdentityUserStore userStore,
        IRolePermissionStore roleStore,
        IPasswordHasherAdapter hasher)
    {
        _userStore = userStore;
        _roleStore = roleStore;
        _hasher = hasher;
    }

    public async Task<IdentityResult<IdentityPrincipal>> HandleAsync(AdminCreateUserCommand command, CancellationToken ct = default)
    {
        var role = command.Role?.Trim();
        if (!string.IsNullOrWhiteSpace(role) && !await _roleStore.RoleExistsAsync(role, ct))
        {
            return IdentityResult<IdentityPrincipal>.InvalidInput("Unknown role.");
        }

        var email = (command.Email ?? string.Empty).Trim();
        var displayName = (command.DisplayName ?? string.Empty).Trim();
        var password = command.Password ?? string.Empty;

        if (email.Length is < 5 or > 256 || !email.Contains('@') || displayName.Length is < 1 or > 160 ||
            password.Length is < 12 or > 1024)
        {
            return IdentityResult<IdentityPrincipal>.InvalidInput("Invalid email/name or password shorter than 12 characters.");
        }

        if (await _userStore.ExistsByEmailAsync(email, ct))
        {
            return IdentityResult<IdentityPrincipal>.Conflict("Account already exists.");
        }

        var user = new UserEntity(email, displayName, "");
        user.SetPasswordHash(_hasher.HashPassword(user, password));

        var principal = await _userStore.CreateUserWithRoleAsync(user, role, ct);
        return IdentityResult<IdentityPrincipal>.Success(principal);
    }
}
