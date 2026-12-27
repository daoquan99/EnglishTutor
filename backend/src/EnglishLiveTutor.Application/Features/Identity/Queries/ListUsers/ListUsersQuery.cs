using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record ListUsersQuery : IQuery<IReadOnlyList<IdentityUserSummary>>;

public sealed class ListUsersQueryHandler : IQueryHandler<ListUsersQuery, IReadOnlyList<IdentityUserSummary>>
{
    private readonly IIdentityUserStore _userStore;

    public ListUsersQueryHandler(IIdentityUserStore userStore)
    {
        _userStore = userStore;
    }

    public Task<IReadOnlyList<IdentityUserSummary>> HandleAsync(ListUsersQuery query, CancellationToken ct = default) =>
        _userStore.ListUsersAsync(ct);
}
