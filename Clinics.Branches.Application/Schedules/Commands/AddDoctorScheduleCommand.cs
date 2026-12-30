namespace Clinics.Branches.Application.Schedules.Commands;

public record AddDoctorScheduleCommand(
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);