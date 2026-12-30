namespace Clinics.Branches.Domain.Entities;

public class DoctorSchedule
{
    public Guid Id { get; private set; }
    public Guid DoctorId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    private DoctorSchedule() { } // لـ EF Core

    public DoctorSchedule(Guid doctorId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        if (doctorId == Guid.Empty)
            throw new ArgumentException("Doctor is required.", nameof(doctorId));

        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time.");

        Id = Guid.NewGuid();
        DoctorId = doctorId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }
}