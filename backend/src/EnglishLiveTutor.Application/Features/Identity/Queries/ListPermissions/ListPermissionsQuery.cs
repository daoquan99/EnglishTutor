using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record ListPermissionsQuery : IQuery<IReadOnlyList<string>>;

public sealed class ListPermissionsQueryHandler : IQueryHandler<ListPermissionsQuery, IReadOnlyList<string>>
{
    private readonly IRolePermissionStore _roleStore;

    public ListPermissionsQueryHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public Task<IReadOnlyList<string>> HandleAsync(ListPermissionsQuery query, CancellationToken ct = default) =>
        _roleStore.ListPermissionsAsync(ct);
}
