using Clinics.Branches.Application.Doctors.Commands;
using Clinics.Branches.Application.Doctors.Queries;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace Clinics.Branches.Presentation.Doctors;

public static class DoctorsEndpoints
{
    public static IEndpointRouteBuilder MapDoctorsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clinics/{clinicId:guid}/doctors")
            .WithTags("Doctors");

        group.MapPost("/", async (
            Guid clinicId,
            CreateDoctorRequest request,
            CreateDoctorHandler handler,
            CancellationToken ct) =>
        {
            var command = new CreateDoctorCommand(
                clinicId,
                request.Name,
                request.Specialty,
                request.AverageVisitMinutes);

            var result = await handler.Handle(command, ct);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            return Results.Created(
                $"/api/clinics/{clinicId}/doctors/{result.Value}",
                new { id = result.Value });
        }).RequireAuthorization(policy => policy.RequireRole("Admin")); ;

        group.MapGet("/", async (
            Guid clinicId,
            GetDoctorsByClinicHandler handler,
            CancellationToken ct) =>
        {
            var doctors = await handler.Handle(new GetDoctorsByClinicQuery(clinicId), ct);
            return Results.Ok(doctors);
        });

        return app;
    }
}

public record CreateDoctorRequest(string Name, string Specialty, int AverageVisitMinutes);