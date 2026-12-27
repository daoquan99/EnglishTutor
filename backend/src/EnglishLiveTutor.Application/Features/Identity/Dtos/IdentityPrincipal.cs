namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record IdentityPrincipal(
    Guid Id,
    string Email,
    string DisplayName,
    string[] Roles,
    string[] Permissions);
