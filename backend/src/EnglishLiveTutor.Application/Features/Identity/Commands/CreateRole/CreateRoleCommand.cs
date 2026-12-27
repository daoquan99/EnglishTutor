using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record CreateRoleCommand(string Name, string Description) : ICommand<IdentityResult<string>>;

public sealed class CreateRoleCommandHandler : ICommandHandler<CreateRoleCommand, IdentityResult<string>>
{
    private readonly IRolePermissionStore _roleStore;

    public CreateRoleCommandHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public async Task<IdentityResult<string>> HandleAsync(CreateRoleCommand command, CancellationToken ct = default)
    {
        RoleEntity role;
        try
        {
            role = new RoleEntity(command.Name, command.Description);
        }
        catch (ArgumentException ex)
        {
            return IdentityResult<string>.InvalidInput(ex.Message);
        }

        var created = await _roleStore.CreateRoleAsync(role, ct);
        return created ? IdentityResult<string>.Success(role.Name) : IdentityResult<string>.Conflict();
    }
}
