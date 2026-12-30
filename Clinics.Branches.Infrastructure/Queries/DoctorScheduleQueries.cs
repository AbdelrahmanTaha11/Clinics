using Clinics.Branches.Application.Schedules.Abstractions;
using Clinics.Branches.Application.Schedules.DTOs;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Queries;

public class DoctorScheduleQueries(BranchesDbContext context) : IDoctorScheduleQueries
{
    public Task<List<DoctorScheduleDto>> GetByDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        return context.DoctorSchedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .Select(s => new DoctorScheduleDto(
                s.Id,
                s.DoctorId,
                s.DayOfWeek,
                s.StartTime,
                s.EndTime))
            .ToListAsync(ct);
    }
}