using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record SetUserEnabledCommand(Guid UserId, bool Enabled, Guid? ActorUserId = null) : ICommand<IdentityResult>;

public sealed class SetUserEnabledCommandHandler : ICommandHandler<SetUserEnabledCommand, IdentityResult>
{
    private readonly IIdentityUserStore _userStore;

    public SetUserEnabledCommandHandler(IIdentityUserStore userStore)
    {
        _userStore = userStore;
    }

    public async Task<IdentityResult> HandleAsync(SetUserEnabledCommand command, CancellationToken ct = default)
    {
        if (!command.Enabled && command.ActorUserId.HasValue && command.ActorUserId.Value == command.UserId)
        {
            return IdentityResult.InvalidInput("Cannot disable your own account.");
        }

        try
        {
            var updated = await _userStore.SetUserEnabledAsync(command.UserId, command.Enabled, ct);
            return updated ? IdentityResult.Success() : IdentityResult.NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return IdentityResult.InvalidInput(ex.Message);
        }
    }
}
