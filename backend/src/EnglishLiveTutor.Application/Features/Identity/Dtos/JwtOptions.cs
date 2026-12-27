namespace EnglishLiveTutor.Application.Features.Identity.Dtos;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "EnglishLiveTutor";
    public string Audience { get; set; } = "EnglishLiveTutor.Client";
    public int ExpiryMinutes { get; set; } = 60;
}
