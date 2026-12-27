using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record DeleteRoleCommand(string Name) : ICommand<IdentityResult>;

public sealed class DeleteRoleCommandHandler : ICommandHandler<DeleteRoleCommand, IdentityResult>
{
    private readonly IRolePermissionStore _roleStore;

    public DeleteRoleCommandHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public async Task<IdentityResult> HandleAsync(DeleteRoleCommand command, CancellationToken ct = default)
    {
        if (IdentityConstants.IsBuiltInRole(command.Name))
        {
            return IdentityResult.InvalidInput("Built-in roles cannot be deleted.");
        }

        var deleted = await _roleStore.DeleteRoleAsync(command.Name, ct);
        return deleted ? IdentityResult.Success() : IdentityResult.NotFound();
    }
}
