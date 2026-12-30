using Clinics.Branches.Application.Clinics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Clinics.Branches.Presentation.Clinics;

public static class BranchesEndpoints
{
    public static IEndpointRouteBuilder MapBranchesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clinics")
            .WithTags("Clinics");

        group.MapPost("/", async (
            CreateClinicRequest request,
            CreateClinicHandler handler,
            CancellationToken ct) =>
        {
            var command = new CreateClinicCommand(request.Name, request.Address);
            var result = await handler.Handle(command, ct);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            return Results.Created($"/api/clinics/{result.Value}", new { id = result.Value });
        });

        return app;
    }
}

public record CreateClinicRequest(string Name, string Address);