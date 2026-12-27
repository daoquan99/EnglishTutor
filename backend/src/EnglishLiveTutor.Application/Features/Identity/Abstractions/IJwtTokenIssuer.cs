namespace EnglishLiveTutor.Application.Features.Identity.Abstractions;

public interface IJwtTokenIssuer
{
    (string Token, DateTimeOffset ExpiresAt) IssueToken(IdentityPrincipal principal);
}
