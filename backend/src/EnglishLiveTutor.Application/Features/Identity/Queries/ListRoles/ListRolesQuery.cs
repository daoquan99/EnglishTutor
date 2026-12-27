using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record ListRolesQuery : IQuery<IReadOnlyList<RoleSummary>>;

public sealed class ListRolesQueryHandler : IQueryHandler<ListRolesQuery, IReadOnlyList<RoleSummary>>
{
    private readonly IRolePermissionStore _roleStore;

    public ListRolesQueryHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public Task<IReadOnlyList<RoleSummary>> HandleAsync(ListRolesQuery query, CancellationToken ct = default) =>
        _roleStore.ListRolesAsync(ct);
}
