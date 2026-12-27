namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record IdentityUserSummary(
    Guid Id,
    string Email,
    string DisplayName,
    bool IsEnabled,
    string[] Roles);
