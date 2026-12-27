using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Domain.Identity;

namespace EnglishLiveTutor.Application.Features.Identity;

public sealed record CreatePermissionCommand(string Code, string Description) : ICommand<IdentityResult<string>>;

public sealed class CreatePermissionCommandHandler : ICommandHandler<CreatePermissionCommand, IdentityResult<string>>
{
    private readonly IRolePermissionStore _roleStore;

    public CreatePermissionCommandHandler(IRolePermissionStore roleStore)
    {
        _roleStore = roleStore;
    }

    public async Task<IdentityResult<string>> HandleAsync(CreatePermissionCommand command, CancellationToken ct = default)
    {
        PermissionEntity permission;
        try
        {
            permission = new PermissionEntity(command.Code, command.Description);
        }
        catch (ArgumentException ex)
        {
            return IdentityResult<string>.InvalidInput(ex.Message);
        }

        var created = await _roleStore.CreatePermissionAsync(permission, ct);
        return created ? IdentityResult<string>.Success(permission.Code) : IdentityResult<string>.Conflict();
    }
}
