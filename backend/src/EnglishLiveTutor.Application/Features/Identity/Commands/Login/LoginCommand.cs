using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record LoginCommand(string Email, string Password) : ICommand<IdentityResult<AuthResult>>;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, IdentityResult<AuthResult>>
{
    private readonly IIdentityUserStore _userStore;
    private readonly IRefreshTokenStore _refreshStore;
    private readonly IPasswordHasherAdapter _hasher;
    private readonly IJwtTokenIssuer _tokenIssuer;

    public LoginCommandHandler(
        IIdentityUserStore userStore,
        IRefreshTokenStore refreshStore,
        IPasswordHasherAdapter hasher,
        IJwtTokenIssuer tokenIssuer)
    {
        _userStore = userStore;
        _refreshStore = refreshStore;
        _hasher = hasher;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<IdentityResult<AuthResult>> HandleAsync(LoginCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrEmpty(command.Password))
            return IdentityResult<AuthResult>.Unauthorized();

        var user = await _userStore.FindByEmailAsync(command.Email, ct);
        if (user is null || !user.IsEnabled)
            return IdentityResult<AuthResult>.Unauthorized();

        if (!_hasher.VerifyPassword(user, user.PasswordHash, command.Password))
            return IdentityResult<AuthResult>.Unauthorized();

        var principal = await _userStore.GetPrincipalByIdAsync(user.Id, ct);
        if (principal is null)
            return IdentityResult<AuthResult>.Unauthorized();

        var (refreshToken, refreshExpires) = await _refreshStore.CreateRefreshTokenAsync(user.Id, ct);
        var (jwt, expires) = _tokenIssuer.IssueToken(principal);

        return IdentityResult<AuthResult>.Success(new AuthResult(
            principal,
            new TokenPair(jwt, refreshToken, expires, refreshExpires)));
    }
}
