using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record GetIdentityPrincipalQuery(Guid UserId) : IQuery<IdentityPrincipal?>;

public sealed class GetIdentityPrincipalQueryHandler : IQueryHandler<GetIdentityPrincipalQuery, IdentityPrincipal?>
{
    private readonly IIdentityUserStore _userStore;

    public GetIdentityPrincipalQueryHandler(IIdentityUserStore userStore)
    {
        _userStore = userStore;
    }

    public async Task<IdentityPrincipal?> HandleAsync(GetIdentityPrincipalQuery query, CancellationToken ct = default)
    {
        if (query.UserId == Guid.Empty) return null;
        return await _userStore.GetPrincipalByIdAsync(query.UserId, ct);
    }
}
