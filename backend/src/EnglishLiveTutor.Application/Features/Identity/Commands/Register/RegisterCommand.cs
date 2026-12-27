using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record RegisterCommand(string Email, string DisplayName, string Password) : ICommand<IdentityResult<AuthResult>>;

public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, IdentityResult<AuthResult>>
{
    private readonly IIdentityUserStore _userStore;
    private readonly IRefreshTokenStore _refreshStore;
    private readonly IPasswordHasherAdapter _hasher;
    private readonly IJwtTokenIssuer _tokenIssuer;

    public RegisterCommandHandler(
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

    public async Task<IdentityResult<AuthResult>> HandleAsync(RegisterCommand command, CancellationToken ct = default)
    {
        var email = (command.Email ?? string.Empty).Trim();
        var displayName = (command.DisplayName ?? string.Empty).Trim();
        var password = command.Password ?? string.Empty;

        if (email.Length is < 5 or > 256 || !email.Contains('@') || displayName.Length is < 1 or > 160 ||
            password.Length is < 12 or > 1024)
        {
            return IdentityResult<AuthResult>.InvalidInput("Invalid email/name or password shorter than 12 characters.");
        }

        if (await _userStore.ExistsByEmailAsync(email, ct))
        {
            return IdentityResult<AuthResult>.Conflict("Account already exists.");
        }

        var user = new UserEntity(email, displayName, "");
        user.SetPasswordHash(_hasher.HashPassword(user, password));

        var principal = await _userStore.CreateUserWithRoleAsync(user, null, ct);
        var (refreshToken, refreshExpires) = await _refreshStore.CreateRefreshTokenAsync(principal.Id, ct);
        var (jwt, expires) = _tokenIssuer.IssueToken(principal);

        return IdentityResult<AuthResult>.Success(new AuthResult(
            principal,
            new TokenPair(jwt, refreshToken, expires, refreshExpires)));
    }
}
