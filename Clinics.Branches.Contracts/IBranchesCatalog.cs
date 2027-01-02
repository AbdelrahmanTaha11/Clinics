namespace Clinics.Branches.Contracts;

public interface IBranchesCatalog
{
    Task<DoctorInfo?> GetDoctorAsync(Guid doctorId, CancellationToken ct);
}

public record DoctorInfo(
    Guid Id,
    Guid ClinicId,
    string Name,
    string Specialty,
    int AverageVisitMinutes,
    List<ScheduleSlot> Schedules);

public record ScheduleSlot(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);