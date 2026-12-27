using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace EnglishLiveTutor.Infrastructure.Identity.Security;

public sealed class PasswordHasherAdapter : IPasswordHasherAdapter
{
    private readonly IPasswordHasher<UserEntity> _hasher;

    public PasswordHasherAdapter(IPasswordHasher<UserEntity> hasher)
    {
        _hasher = hasher;
    }

    public string HashPassword(UserEntity user, string password) =>
        _hasher.HashPassword(user, password);

    public bool VerifyPassword(UserEntity user, string hashedPassword, string providedPassword)
    {
        if (string.IsNullOrEmpty(hashedPassword) || string.IsNullOrEmpty(providedPassword))
            return false;

        var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}
