using Clinics.Branches.Application.Clinics.Commands;
using Clinics.Branches.Application.Clinics.Queries;
using Clinics.Branches.Presentation.Doctors;
using Clinics.Branches.Presentation.Schedules;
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
        }).RequireAuthorization(policy => policy.RequireRole("Admin"));
           

        group.MapGet("/", async (
    GetClinicsHandler handler,
    CancellationToken ct) =>
        {
            var clinics = await handler.Handle(new GetClinicsQuery(), ct);
            return Results.Ok(clinics);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            GetClinicByIdHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.Handle(new GetClinicByIdQuery(id), ct);

            if (!result.IsSuccess)
            {
                return Results.NotFound(new { error = result.Error });
            }

            return Results.Ok(result.Value);
        });
        app.MapDoctorsEndpoints();
        app.MapDoctorSchedulesEndpoints();

        return app;
    }
}

public record CreateClinicRequest(string Name, string Address);