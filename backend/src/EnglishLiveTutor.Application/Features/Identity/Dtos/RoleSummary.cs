namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record RoleSummary(
    Guid Id,
    string Name,
    string Description,
    string[] Permissions);
