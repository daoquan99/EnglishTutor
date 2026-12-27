using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record DeletePermissionCommand(string Code) : ICommand<IdentityResult>;

public sealed class DeletePermissionCommandHandler : ICommandHandler<DeletePermissionCommand, IdentityResult>
{
    private readonly IRolePermissionStore _roleStore;

    public DeletePermissionCommandHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public async Task<IdentityResult> HandleAsync(DeletePermissionCommand command, CancellationToken ct = default)
    {
        if (IdentityConstants.IsBuiltInPermission(command.Code))
        {
            return IdentityResult.InvalidInput("Built-in permissions cannot be deleted.");
        }

        var deleted = await _roleStore.DeletePermissionAsync(command.Code, ct);
        return deleted ? IdentityResult.Success() : IdentityResult.NotFound();
    }
}
