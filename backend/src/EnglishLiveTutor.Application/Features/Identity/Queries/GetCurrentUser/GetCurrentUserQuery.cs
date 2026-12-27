using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record GetCurrentUserQuery(Guid UserId) : IQuery<IdentityResult<IdentityPrincipal>>;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, IdentityResult<IdentityPrincipal>>
{
    private readonly IIdentityUserStore _userStore;

    public GetCurrentUserQueryHandler(IIdentityUserStore userStore)
    {
        _userStore = userStore;
    }

    public async Task<IdentityResult<IdentityPrincipal>> HandleAsync(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        if (query.UserId == Guid.Empty)
            return IdentityResult<IdentityPrincipal>.Unauthorized();

        var principal = await _userStore.GetPrincipalByIdAsync(query.UserId, ct);
        return principal is null
            ? IdentityResult<IdentityPrincipal>.Unauthorized()
            : IdentityResult<IdentityPrincipal>.Success(principal);
    }
}
