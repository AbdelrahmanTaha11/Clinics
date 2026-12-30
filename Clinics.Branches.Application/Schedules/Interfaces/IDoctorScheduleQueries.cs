using Clinics.Branches.Application.Schedules.DTOs;

namespace Clinics.Branches.Application.Schedules.Abstractions;

public interface IDoctorScheduleQueries
{
    Task<List<DoctorScheduleDto>> GetByDoctorAsync(Guid doctorId, CancellationToken ct);
}