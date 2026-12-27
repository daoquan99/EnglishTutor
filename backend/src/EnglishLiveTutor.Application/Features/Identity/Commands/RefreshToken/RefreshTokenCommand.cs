using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<IdentityResult<AuthResult>>;

public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, IdentityResult<AuthResult>>
{
    private readonly IRefreshTokenStore _refreshStore;
    private readonly IJwtTokenIssuer _tokenIssuer;

    public RefreshTokenCommandHandler(
        IRefreshTokenStore refreshStore,
        IJwtTokenIssuer tokenIssuer)
    {
        _refreshStore = refreshStore;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<IdentityResult<AuthResult>> HandleAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            return IdentityResult<AuthResult>.Unauthorized();

        var rotated = await _refreshStore.RotateRefreshTokenAsync(command.RefreshToken, ct);
        if (rotated is null)
            return IdentityResult<AuthResult>.Unauthorized();

        var (jwt, expires) = _tokenIssuer.IssueToken(rotated.Value.User);

        return IdentityResult<AuthResult>.Success(new AuthResult(
            rotated.Value.User,
            new TokenPair(jwt, rotated.Value.RefreshToken, expires, rotated.Value.ExpiresAt)));
    }
}
