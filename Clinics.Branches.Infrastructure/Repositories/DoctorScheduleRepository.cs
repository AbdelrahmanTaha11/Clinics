using Clinics.Branches.Application.Schedules.Abstractions;
using Clinics.Branches.Domain.Entities;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Repositories;

public class DoctorScheduleRepository(BranchesDbContext context) : IDoctorScheduleRepository
{
    public Task<bool> HasOverlapAsync(
        Guid doctorId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        CancellationToken ct)
    {
        return context.DoctorSchedules.AnyAsync(
            s => s.DoctorId == doctorId
                && s.DayOfWeek == dayOfWeek
                && s.StartTime < endTime
                && startTime < s.EndTime,
            ct);
    }

    public void Add(DoctorSchedule schedule)
    {
        context.DoctorSchedules.Add(schedule);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        return context.SaveChangesAsync(ct);
    }
}