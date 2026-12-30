namespace Clinics.Branches.Application.Schedules.DTOs;

public record DoctorScheduleDto(
    Guid Id,
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);