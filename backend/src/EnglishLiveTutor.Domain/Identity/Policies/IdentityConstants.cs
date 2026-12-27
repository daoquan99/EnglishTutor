namespace EnglishLiveTutor.Domain.Identity;

public static class IdentityConstants
{
    public const string AdminRole = "Admin";
    public const string TeacherRole = "Teacher";
    public const string StudentRole = "Student";

    public static readonly IReadOnlySet<string> BuiltInRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        AdminRole,
        TeacherRole,
        StudentRole
    };

    public static readonly IReadOnlySet<string> BuiltInPermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "users.read",
        "users.manage",
        "roles.read",
        "roles.manage",
        "prompts.read",
        "prompts.manage",
        "voices.manage"
    };

    public static bool IsBuiltInRole(string name) => BuiltInRoles.Contains(name?.Trim() ?? string.Empty);

    public static bool IsBuiltInPermission(string code) => BuiltInPermissions.Contains(code?.Trim() ?? string.Empty);
}
