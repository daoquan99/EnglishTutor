using System.Text.RegularExpressions;
using EnglishLiveTutor.Domain.Common.Primitives;

namespace EnglishLiveTutor.Domain.Identity;

public sealed partial class PermissionEntity : AggregateRoot<Guid>
{
    private static readonly Regex CodePattern = new(@"^[a-z][a-z0-9._-]+$", RegexOptions.Compiled);

    public string Code { get; private set; } = "";
    public string Description { get; private set; } = "";

    private PermissionEntity() { }

    public PermissionEntity(string code, string description = "")
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Permission code is required.", nameof(code));

        var trimmedCode = code.Trim().ToLowerInvariant();
        if (trimmedCode.Length is < 3 or > 128 || !CodePattern.IsMatch(trimmedCode))
            throw new ArgumentException("Permission code must be 3-128 lowercase characters and match pattern '^[a-z][a-z0-9._-]+$'.", nameof(code));

        var trimmedDesc = (description ?? string.Empty).Trim();
        if (trimmedDesc.Length > 500)
            throw new ArgumentException("Permission description cannot exceed 500 characters.", nameof(description));

        Id = Guid.NewGuid();
        Code = trimmedCode;
        Description = trimmedDesc;
    }

    public void UpdateDescription(string description)
    {
        var trimmedDesc = (description ?? string.Empty).Trim();
        if (trimmedDesc.Length > 500)
            throw new ArgumentException("Permission description cannot exceed 500 characters.", nameof(description));

        Description = trimmedDesc;
    }
}
