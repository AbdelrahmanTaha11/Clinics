using Clinics.Branches.Domain.Entities;

namespace Clinics.Branches.Application.Schedules.Abstractions;

public interface IDoctorScheduleRepository
{
    Task<bool> HasOverlapAsync(
        Guid doctorId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        CancellationToken ct);

    void Add(DoctorSchedule schedule);
    Task SaveChangesAsync(CancellationToken ct);
}