using System.Security.Claims;
using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Features.Identity;
using Microsoft.AspNetCore.RateLimiting;

namespace EnglishLiveTutor.Api.Endpoints;

public static class IdentityEndpoints
{
    public sealed record RegisterRequest(string Email, string DisplayName, string Password);
    public sealed record LoginRequest(string Email, string Password);
    public sealed record RefreshRequest(string RefreshToken);
    public sealed record CreateRoleRequest(string Name, string Description);
    public sealed record CreatePermissionRequest(string Code, string Description);
    public sealed record AdminCreateUserRequest(string Email, string DisplayName, string Password, string? Role);
    public sealed record SetEnabledRequest(bool Enabled);
    public sealed record SetMembershipRequest(bool Assigned);
    public sealed record SetPermissionRequest(bool Granted);

    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth").WithTags("Authentication");

        auth.MapPost("/register", async (
            RegisterRequest request,
            ICommandHandler<RegisterCommand, IdentityResult<AuthResult>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new RegisterCommand(request.Email, request.DisplayName, request.Password), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Ok(result.Value),
                IdentityResultStatus.Conflict => Results.Conflict(new { error = result.ErrorMessage ?? "Account already exists." }),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireRateLimiting("auth");

        auth.MapPost("/login", async (
            LoginRequest request,
            ICommandHandler<LoginCommand, IdentityResult<AuthResult>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new LoginCommand(request.Email, request.Password), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Ok(result.Value),
                _ => Results.Unauthorized()
            };
        }).RequireRateLimiting("auth");

        auth.MapPost("/refresh", async (
            RefreshRequest request,
            ICommandHandler<RefreshTokenCommand, IdentityResult<AuthResult>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new RefreshTokenCommand(request.RefreshToken), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Ok(result.Value),
                _ => Results.Unauthorized()
            };
        }).RequireRateLimiting("auth");

        auth.MapPost("/logout", async (
            RefreshRequest request,
            ICommandHandler<LogoutCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new LogoutCommand(request.RefreshToken), ct);
            return Results.NoContent();
        }).RequireRateLimiting("auth");

        auth.MapGet("/me", async (
            ClaimsPrincipal actor,
            IQueryHandler<GetCurrentUserQuery, IdentityResult<IdentityPrincipal>> handler,
            CancellationToken ct) =>
        {
            if (!Guid.TryParse(actor.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
                return Results.Unauthorized();

            var result = await handler.HandleAsync(new GetCurrentUserQuery(id), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Ok(result.Value),
                _ => Results.Unauthorized()
            };
        }).RequireAuthorization();

        var admin = app.MapGroup("/api/admin").WithTags("Administration").RequireAuthorization();

        admin.MapPost("/users", async (
            AdminCreateUserRequest request,
            ICommandHandler<AdminCreateUserCommand, IdentityResult<IdentityPrincipal>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(
                new AdminCreateUserCommand(request.Email, request.DisplayName, request.Password, request.Role), ct);

            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Created($"/api/admin/users/{result.Value!.Id}", result.Value),
                IdentityResultStatus.Conflict => Results.Conflict(new { error = result.ErrorMessage ?? "Account already exists." }),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("users.manage");

        admin.MapGet("/users", async (
            IQueryHandler<ListUsersQuery, IReadOnlyList<IdentityUserSummary>> handler,
            CancellationToken ct) =>
            Results.Ok(await handler.HandleAsync(new ListUsersQuery(), ct)))
            .RequireAuthorization("users.read");

        admin.MapPut("/users/{id:guid}/enabled", async (
            Guid id,
            SetEnabledRequest request,
            ClaimsPrincipal actor,
            ICommandHandler<SetUserEnabledCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            Guid? actorId = Guid.TryParse(actor.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : null;
            var result = await handler.HandleAsync(new SetUserEnabledCommand(id, request.Enabled, actorId), ct);

            return result.Status switch
            {
                IdentityResultStatus.Success => Results.NoContent(),
                IdentityResultStatus.NotFound => Results.NotFound(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("users.manage");

        admin.MapPut("/users/{id:guid}/roles/{role}", async (
            Guid id,
            string role,
            SetMembershipRequest request,
            ClaimsPrincipal actor,
            ICommandHandler<SetUserRoleCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            Guid? actorId = Guid.TryParse(actor.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : null;
            var result = await handler.HandleAsync(new SetUserRoleCommand(id, role, request.Assigned, actorId), ct);

            return result.Status switch
            {
                IdentityResultStatus.Success => Results.NoContent(),
                IdentityResultStatus.NotFound => Results.NotFound(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("users.manage");

        admin.MapPost("/roles", async (
            CreateRoleRequest request,
            ICommandHandler<CreateRoleCommand, IdentityResult<string>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new CreateRoleCommand(request.Name, request.Description), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Created($"/api/admin/roles/{result.Value}", new { Name = result.Value }),
                IdentityResultStatus.Conflict => Results.Conflict(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("roles.manage");

        admin.MapDelete("/roles/{name}", async (
            string name,
            ICommandHandler<DeleteRoleCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new DeleteRoleCommand(name), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.NoContent(),
                IdentityResultStatus.NotFound => Results.NotFound(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("roles.manage");

        admin.MapPost("/permissions", async (
            CreatePermissionRequest request,
            ICommandHandler<CreatePermissionCommand, IdentityResult<string>> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new CreatePermissionCommand(request.Code, request.Description), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.Created($"/api/admin/permissions/{result.Value}", new { Code = result.Value }),
                IdentityResultStatus.Conflict => Results.Conflict(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("roles.manage");

        admin.MapDelete("/permissions/{code}", async (
            string code,
            ICommandHandler<DeletePermissionCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new DeletePermissionCommand(code), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.NoContent(),
                IdentityResultStatus.NotFound => Results.NotFound(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("roles.manage");

        admin.MapGet("/roles", async (
            IQueryHandler<ListRolesQuery, IReadOnlyList<RoleSummary>> handler,
            CancellationToken ct) =>
            Results.Ok(await handler.HandleAsync(new ListRolesQuery(), ct)))
            .RequireAuthorization("roles.read");

        admin.MapGet("/permissions", async (
            IQueryHandler<ListPermissionsQuery, IReadOnlyList<string>> handler,
            CancellationToken ct) =>
            Results.Ok(await handler.HandleAsync(new ListPermissionsQuery(), ct)))
            .RequireAuthorization("roles.read");

        admin.MapPut("/roles/{role}/permissions/{code}", async (
            string role,
            string code,
            SetPermissionRequest request,
            ICommandHandler<SetRolePermissionCommand, IdentityResult> handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new SetRolePermissionCommand(role, code, request.Granted), ct);
            return result.Status switch
            {
                IdentityResultStatus.Success => Results.NoContent(),
                IdentityResultStatus.NotFound => Results.NotFound(),
                _ => Results.BadRequest(new { error = result.ErrorMessage })
            };
        }).RequireAuthorization("roles.manage");

        return app;
    }
}
