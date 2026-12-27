using EnglishLiveTutor.Domain.Common.Primitives;

namespace EnglishLiveTutor.Domain.Identity;

public sealed class RoleEntity : AggregateRoot<Guid>
{
    public string Name { get; private set; } = "";
    public string Description { get; private set; } = "";

    private RoleEntity() { }

    public RoleEntity(string name, string description = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.", nameof(name));

        var trimmedName = name.Trim();
        if (trimmedName.Length is < 2 or > 64)
            throw new ArgumentException("Role name must be between 2 and 64 characters.", nameof(name));

        var trimmedDesc = (description ?? string.Empty).Trim();
        if (trimmedDesc.Length > 500)
            throw new ArgumentException("Role description cannot exceed 500 characters.", nameof(description));

        Id = Guid.NewGuid();
        Name = trimmedName;
        Description = trimmedDesc;
    }

    public void UpdateDescription(string description)
    {
        var trimmedDesc = (description ?? string.Empty).Trim();
        if (trimmedDesc.Length > 500)
            throw new ArgumentException("Role description cannot exceed 500 characters.", nameof(description));

        Description = trimmedDesc;
    }
}
