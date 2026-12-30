using Clinics.Branches.Application.Schedules.Abstractions;
using Clinics.Branches.Application.Schedules.DTOs;

namespace Clinics.Branches.Application.Schedules.Queries;

public record GetDoctorSchedulesQuery(Guid DoctorId);

public class GetDoctorSchedulesHandler(IDoctorScheduleQueries queries)
{
    public Task<List<DoctorScheduleDto>> Handle(GetDoctorSchedulesQuery query, CancellationToken ct)
    {
        return queries.GetByDoctorAsync(query.DoctorId, ct);
    }
}