namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record AuthResult(
    IdentityPrincipal User,
    TokenPair Tokens);
