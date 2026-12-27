using EnglishLiveTutor.Domain.Common.Primitives;

namespace EnglishLiveTutor.Domain.Identity;

public sealed class UserEntity : AggregateRoot<Guid>
{
    public string Email { get; private set; } = "";
    public string NormalizedEmail { get; private set; } = "";
    public string DisplayName { get; private set; } = "";
    public string PasswordHash { get; private set; } = "";
    public bool IsEnabled { get; private set; } = true;

    private UserEntity() { }

    public UserEntity(string email, string displayName, string passwordHash = "")
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        var trimmedEmail = email.Trim();
        if (trimmedEmail.Length is < 5 or > 256 || !trimmedEmail.Contains('@'))
            throw new ArgumentException("Invalid email format or length (must be 5-256 characters and contain '@').", nameof(email));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        var trimmedName = displayName.Trim();
        if (trimmedName.Length is < 1 or > 160)
            throw new ArgumentException("Display name must be between 1 and 160 characters.", nameof(displayName));

        Id = Guid.NewGuid();
        Email = trimmedEmail;
        NormalizedEmail = NormalizeEmail(trimmedEmail);
        DisplayName = trimmedName;
        PasswordHash = passwordHash ?? string.Empty;
        IsEnabled = true;
    }

    public static string NormalizeEmail(string email) =>
        (email ?? string.Empty).Trim().ToUpperInvariant();

    public void SetPasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Password hash cannot be empty.", nameof(hash));

        PasswordHash = hash;
    }

    public void SetEnabled(bool enabled) => IsEnabled = enabled;

    public void Rename(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        var trimmedName = displayName.Trim();
        if (trimmedName.Length is < 1 or > 160)
            throw new ArgumentException("Display name must be between 1 and 160 characters.", nameof(displayName));

        DisplayName = trimmedName;
    }
}
