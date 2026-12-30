using Clinics.Identity.Application.Auth.Commands;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Clinics.Identity.Presentation.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            RegisterUserHandler handler,
            CancellationToken ct) =>
        {
            var command = new RegisterUserCommand(request.FullName, request.Email, request.Password);
            var result = await handler.Handle(command, ct);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            return Results.Created($"/api/users/{result.Value!.UserId}", result.Value);
        });

        group.MapPost("/login", async (
            LoginRequest request,
            LoginHandler handler,
            CancellationToken ct) =>
        {
            var command = new LoginCommand(request.Email, request.Password);
            var result = await handler.Handle(command, ct);

            if (!result.IsSuccess)
            {
                return Results.Json(
                    new { error = result.Error },
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            return Results.Ok(result.Value);
        });

        return app;
    }
}

public record RegisterRequest(string FullName, string Email, string Password);
public record LoginRequest(string Email, string Password);