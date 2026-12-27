using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record SetUserRoleCommand(Guid UserId, string Role, bool Assigned, Guid? ActorUserId = null) : ICommand<IdentityResult>;

public sealed class SetUserRoleCommandHandler : ICommandHandler<SetUserRoleCommand, IdentityResult>
{
    private readonly IIdentityUserStore _userStore;

    public SetUserRoleCommandHandler(IIdentityUserStore userStore)
    {
        _userStore = userStore;
    }

    public async Task<IdentityResult> HandleAsync(SetUserRoleCommand command, CancellationToken ct = default)
    {
        var role = command.Role?.Trim() ?? string.Empty;
        if (!command.Assigned && string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) &&
            command.ActorUserId.HasValue && command.ActorUserId.Value == command.UserId)
        {
            return IdentityResult.InvalidInput("Cannot remove your own Admin role.");
        }

        try
        {
            var updated = await _userStore.SetUserRoleAsync(command.UserId, role, command.Assigned, ct);
            return updated ? IdentityResult.Success() : IdentityResult.NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return IdentityResult.InvalidInput(ex.Message);
        }
    }
}
