using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record LogoutCommand(string RefreshToken) : ICommand<IdentityResult>;

public sealed class LogoutCommandHandler : ICommandHandler<LogoutCommand, IdentityResult>
{
    private readonly IRefreshTokenStore _refreshStore;

    public LogoutCommandHandler(IRefreshTokenStore refreshStore)
    {
        _refreshStore = refreshStore;
    }

    public async Task<IdentityResult> HandleAsync(LogoutCommand command, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(command.RefreshToken))
        {
            await _refreshStore.RevokeRefreshTokenAsync(command.RefreshToken, null, ct);
        }

        return IdentityResult.Success();
    }
}
