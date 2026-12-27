using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record SetRolePermissionCommand(string Role, string Permission, bool Granted) : ICommand<IdentityResult>;

public sealed class SetRolePermissionCommandHandler : ICommandHandler<SetRolePermissionCommand, IdentityResult>
{
    private readonly IRolePermissionStore _roleStore;

    public SetRolePermissionCommandHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public async Task<IdentityResult> HandleAsync(SetRolePermissionCommand command, CancellationToken ct = default)
    {
        var role = command.Role?.Trim() ?? string.Empty;
        var permission = command.Permission?.Trim() ?? string.Empty;

        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) && !command.Granted)
        {
            return IdentityResult.InvalidInput("Cannot revoke built-in Admin permissions.");
        }

        try
        {
            var updated = await _roleStore.SetRolePermissionAsync(role, permission, command.Granted, ct);
            return updated ? IdentityResult.Success() : IdentityResult.NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return IdentityResult.InvalidInput(ex.Message);
        }
    }
}
