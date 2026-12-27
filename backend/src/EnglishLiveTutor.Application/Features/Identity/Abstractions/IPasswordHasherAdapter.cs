using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity.Abstractions;

public interface IPasswordHasherAdapter
{
    string HashPassword(UserEntity user, string password);
    bool VerifyPassword(UserEntity user, string hashedPassword, string providedPassword);
}
