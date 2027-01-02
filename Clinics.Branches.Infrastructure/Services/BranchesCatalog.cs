using Clinics.Branches.Contracts;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Services;

public class BranchesCatalog(BranchesDbContext context) : IBranchesCatalog
{
    public async Task<DoctorInfo?> GetDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        var doctor = await context.Doctors
            .AsNoTracking()
            .Where(d => d.Id == doctorId)
            .Select(d => new
            {
                d.Id,
                d.ClinicId,
                d.Name,
                d.Specialty,
                d.AverageVisitMinutes
            })
            .FirstOrDefaultAsync(ct);

        if (doctor is null)
            return null;

        var schedules = await context.DoctorSchedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .Select(s => new ScheduleSlot(s.DayOfWeek, s.StartTime, s.EndTime))
            .ToListAsync(ct);

        return new DoctorInfo(
            doctor.Id,
            doctor.ClinicId,
            doctor.Name,
            doctor.Specialty,
            doctor.AverageVisitMinutes,
            schedules);
    }
}