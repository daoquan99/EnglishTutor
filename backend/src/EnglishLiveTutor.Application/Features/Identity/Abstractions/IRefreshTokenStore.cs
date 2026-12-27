namespace EnglishLiveTutor.Application.Features.Identity.Abstractions;

public interface IRefreshTokenStore
{
    Task<(string RefreshToken, DateTimeOffset ExpiresAt)> CreateRefreshTokenAsync(Guid userId, CancellationToken ct);
    Task<(IdentityPrincipal User, string RefreshToken, DateTimeOffset ExpiresAt)?> RotateRefreshTokenAsync(string presentedToken, CancellationToken ct);
    Task RevokeRefreshTokenAsync(string presentedToken, Guid? expectedUserId, CancellationToken ct);
}
