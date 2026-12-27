using EnglishLiveTutor.Domain.Common.Abstractions;
using EnglishLiveTutor.Domain.Identity;
using EnglishLiveTutor.Domain.Prompts;
using EnglishLiveTutor.Domain.TeacherVoices;
using Xunit;

namespace EnglishLiveTutor.Domain.Tests;

public sealed class IdentityAndCatalogDomainTests
{
    [Fact]
    public void IdentityAggregates_HaveAuditAndLogicalDeletion()
    {
        var user = new UserEntity("  Learner@Example.com ", "Learner", "hashed");
        Assert.Equal("LEARNER@EXAMPLE.COM", user.NormalizedEmail);
        Assert.IsAssignableFrom<IAuditable>(user);
        Assert.IsAssignableFrom<ISoftDeletable>(user);
        user.SetEnabled(false);
        Assert.False(user.IsEnabled);
        var role = new RoleEntity("Teacher", "Teaches English");
        Assert.IsAssignableFrom<ISoftDeletable>(role);
    }

    [Fact]
    public void RefreshToken_Revoke_IsIdempotent()
    {
        var now = DateTimeOffset.UtcNow;
        var refresh = new RefreshTokenEntity(Guid.NewGuid(), "HASH", now.AddDays(1));
        refresh.Revoke(now);
        refresh.Revoke(now.AddDays(1));
        Assert.Equal(now, refresh.RevokedAt);
    }

    [Fact]
    public void UserEntity_EnforcesInvariants()
    {
        // Invalid email tests
        Assert.Throws<ArgumentException>(() => new UserEntity("", "Valid Name", "hash"));
        Assert.Throws<ArgumentException>(() => new UserEntity("invalid-email", "Valid Name", "hash"));
        Assert.Throws<ArgumentException>(() => new UserEntity(new string('a', 255) + "@b.c", "Valid Name", "hash"));

        // Invalid display name tests
        Assert.Throws<ArgumentException>(() => new UserEntity("valid@example.com", "", "hash"));
        Assert.Throws<ArgumentException>(() => new UserEntity("valid@example.com", new string('x', 161), "hash"));

        // Valid creation & mutation
        var user = new UserEntity("  valid@example.com  ", "  Valid Name  ", "initial_hash");
        Assert.Equal("valid@example.com", user.Email);
        Assert.Equal("VALID@EXAMPLE.COM", user.NormalizedEmail);
        Assert.Equal("Valid Name", user.DisplayName);
        Assert.True(user.IsEnabled);

        user.Rename("New Name");
        Assert.Equal("New Name", user.DisplayName);
        Assert.Throws<ArgumentException>(() => user.Rename(""));

        user.SetPasswordHash("new_hash");
        Assert.Equal("new_hash", user.PasswordHash);
        Assert.Throws<ArgumentException>(() => user.SetPasswordHash(""));
    }

    [Fact]
    public void RoleEntity_EnforcesInvariants()
    {
        Assert.Throws<ArgumentException>(() => new RoleEntity("", "desc"));
        Assert.Throws<ArgumentException>(() => new RoleEntity("A", "desc")); // < 2 chars
        Assert.Throws<ArgumentException>(() => new RoleEntity(new string('r', 65), "desc"));
        Assert.Throws<ArgumentException>(() => new RoleEntity("Manager", new string('d', 501)));

        var role = new RoleEntity("  Manager  ", "  Operations manager  ");
        Assert.Equal("Manager", role.Name);
        Assert.Equal("Operations manager", role.Description);

        role.UpdateDescription("Updated description");
        Assert.Equal("Updated description", role.Description);
        Assert.Throws<ArgumentException>(() => role.UpdateDescription(new string('d', 501)));
    }

    [Fact]
    public void PermissionEntity_EnforcesInvariants()
    {
        Assert.Throws<ArgumentException>(() => new PermissionEntity("", "desc"));
        Assert.Throws<ArgumentException>(() => new PermissionEntity("ab", "desc")); // < 3 chars
        Assert.Throws<ArgumentException>(() => new PermissionEntity("invalid code", "desc")); // spaces not allowed
        Assert.Throws<ArgumentException>(() => new PermissionEntity("!invalid", "desc")); // special character not allowed
        Assert.Throws<ArgumentException>(() => new PermissionEntity("123invalid", "desc")); // must start with letter
        Assert.Throws<ArgumentException>(() => new PermissionEntity("valid.code", new string('d', 501)));

        var perm = new PermissionEntity("  reports.view  ", "  View reports  ");
        Assert.Equal("reports.view", perm.Code);
        Assert.Equal("View reports", perm.Description);
    }

    [Fact]
    public void RefreshTokenEntity_EnforcesInvariants()
    {
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<ArgumentException>(() => new RefreshTokenEntity(Guid.Empty, "hash", now));
        Assert.Throws<ArgumentException>(() => new RefreshTokenEntity(Guid.NewGuid(), "", now));
        Assert.Throws<ArgumentException>(() => new RefreshTokenEntity(Guid.NewGuid(), "hash", default));

        var userId = Guid.NewGuid();
        var token = new RefreshTokenEntity(userId, "token_hash_123", now.AddDays(7));
        Assert.Equal(userId, token.UserId);
        Assert.Equal("token_hash_123", token.TokenHash);
        Assert.Null(token.RevokedAt);
        Assert.Null(token.ReplacedByTokenId);

        var replaceId = Guid.NewGuid();
        token.Revoke(now, replaceId);
        Assert.Equal(now, token.RevokedAt);
        Assert.Equal(replaceId, token.ReplacedByTokenId);

        // Idempotent: second revoke is a no-op
        token.Revoke(now.AddDays(1), Guid.NewGuid());
        Assert.Equal(now, token.RevokedAt);
        Assert.Equal(replaceId, token.ReplacedByTokenId);
    }

    [Fact]
    public void IdentityConstants_ContainExpectedBuiltIns()
    {
        Assert.True(IdentityConstants.IsBuiltInRole("Admin"));
        Assert.True(IdentityConstants.IsBuiltInRole("Teacher"));
        Assert.True(IdentityConstants.IsBuiltInRole("Student"));
        Assert.False(IdentityConstants.IsBuiltInRole("CustomRole"));

        Assert.True(IdentityConstants.IsBuiltInPermission("users.read"));
        Assert.True(IdentityConstants.IsBuiltInPermission("users.manage"));
        Assert.True(IdentityConstants.IsBuiltInPermission("roles.read"));
        Assert.True(IdentityConstants.IsBuiltInPermission("roles.manage"));
        Assert.True(IdentityConstants.IsBuiltInPermission("prompts.read"));
        Assert.True(IdentityConstants.IsBuiltInPermission("prompts.manage"));
        Assert.True(IdentityConstants.IsBuiltInPermission("voices.manage"));
        Assert.False(IdentityConstants.IsBuiltInPermission("custom.permission"));
    }

    [Fact]
    public void Prompt_VersionIncrements_WhenUpdated()
    {
        var prompt = new AiPromptTemplateEntity("cefr.A1", "CEFR", "Original");
        prompt.Update("Updated A1 prompt", false);
        Assert.Equal(2, prompt.Version);
        Assert.Equal("Updated A1 prompt", prompt.Content);
        Assert.False(prompt.IsEnabled);
        Assert.Throws<ArgumentException>(() => prompt.Update("", true));
    }

    [Fact]
    public void TeacherVoice_StoresGoogleCodeAndRecommendation()
    {
        var voice = new TeacherVoiceEntity("Aoede", "Female", "Breezy", "Warm voice",
            "Aoede (Nữ)", "Ấm áp", 1, true);
        Assert.Equal("Aoede", voice.Code);
        Assert.True(voice.IsRecommended);
        voice.SetEnabled(false);
        Assert.False(voice.IsEnabled);
    }
}
