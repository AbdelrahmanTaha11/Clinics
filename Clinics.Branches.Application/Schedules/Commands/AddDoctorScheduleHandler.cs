using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Application.Schedules.Abstractions;
using Clinics.Branches.Domain.Entities;
using Clinics.Shared;

namespace Clinics.Branches.Application.Schedules.Commands;

public class AddDoctorScheduleHandler(
    IDoctorScheduleRepository scheduleRepository,
    IDoctorRepository doctorRepository)
{
    public async Task<Result<Guid>> Handle(AddDoctorScheduleCommand command, CancellationToken ct)
    {
        if (command.DoctorId == Guid.Empty)
            return Result<Guid>.Failure("Doctor is required.");

        if (!Enum.IsDefined(command.DayOfWeek))
            return Result<Guid>.Failure("Invalid day of week.");

        if (command.StartTime >= command.EndTime)
            return Result<Guid>.Failure("Start time must be before end time.");

        if (!await doctorRepository.ExistsByIdAsync(command.DoctorId, ct))
            return Result<Guid>.Failure("Doctor not found.");

        if (await scheduleRepository.HasOverlapAsync(
            command.DoctorId,
            command.DayOfWeek,
            command.StartTime,
            command.EndTime,
            ct))
        {
            return Result<Guid>.Failure("This schedule overlaps with an existing shift.");
        }

        var schedule = new DoctorSchedule(
            command.DoctorId,
            command.DayOfWeek,
            command.StartTime,
            command.EndTime);

        scheduleRepository.Add(schedule);
        await scheduleRepository.SaveChangesAsync(ct);

        return Result<Guid>.Success(schedule.Id);
    }
}