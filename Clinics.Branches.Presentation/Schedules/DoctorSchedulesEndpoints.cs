using Clinics.Branches.Application.Schedules.Commands;
using Clinics.Branches.Application.Schedules.Queries;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Clinics.Branches.Presentation.Schedules;

public static class DoctorSchedulesEndpoints
{
    public static IEndpointRouteBuilder MapDoctorSchedulesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/doctors/{doctorId:guid}/schedules")
            .WithTags("Doctor Schedules");

        group.MapPost("/", async (
            Guid doctorId,
            AddDoctorScheduleRequest request,
            AddDoctorScheduleHandler handler,
            CancellationToken ct) =>
        {
            var command = new AddDoctorScheduleCommand(
                doctorId,
                request.DayOfWeek,
                request.StartTime,
                request.EndTime);

            var result = await handler.Handle(command, ct);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            return Results.Created(
                $"/api/doctors/{doctorId}/schedules/{result.Value}",
                new { id = result.Value });
        }).RequireAuthorization(policy => policy.RequireRole("Admin")); ;

        group.MapGet("/", async (
            Guid doctorId,
            GetDoctorSchedulesHandler handler,
            CancellationToken ct) =>
        {
            var schedules = await handler.Handle(new GetDoctorSchedulesQuery(doctorId), ct);
            return Results.Ok(schedules);
        });

        return app;
    }
}

public record AddDoctorScheduleRequest(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);