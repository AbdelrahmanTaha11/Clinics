using Clinics.Appointments.Domain.Enums;

namespace Clinics.Appointments.Domain.Entities;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid ClinicId { get; private set; }
    public Guid DoctorId { get; private set; }
    public Guid PatientId { get; private set; }
    public DateOnly AppointmentDate { get; private set; }
    public int QueueNumber { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Appointment() { } // لـ EF Core

    public Appointment(
        Guid clinicId,
        Guid doctorId,
        Guid patientId,
        DateOnly appointmentDate,
        int queueNumber)
    {
        if (clinicId == Guid.Empty)
            throw new ArgumentException("Clinic is required.", nameof(clinicId));
        if (doctorId == Guid.Empty)
            throw new ArgumentException("Doctor is required.", nameof(doctorId));
        if (patientId == Guid.Empty)
            throw new ArgumentException("Patient is required.", nameof(patientId));
        if (queueNumber <= 0)
            throw new ArgumentException("Queue number must be positive.", nameof(queueNumber));

        Id = Guid.NewGuid();
        ClinicId = clinicId;
        DoctorId = doctorId;
        PatientId = patientId;
        AppointmentDate = appointmentDate;
        QueueNumber = queueNumber;
        Status = AppointmentStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Confirm()
    {
        if (Status != AppointmentStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm appointment in status '{Status}'.");

        Status = AppointmentStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled or AppointmentStatus.NoShow)
            throw new InvalidOperationException($"Cannot cancel appointment in status '{Status}'.");

        Status = AppointmentStatus.Cancelled;
    }

    public void CheckIn()
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException($"Cannot check in appointment in status '{Status}'.");

        Status = AppointmentStatus.CheckedIn;
    }

    public void Call()
    {
        if (Status != AppointmentStatus.CheckedIn)
            throw new InvalidOperationException($"Cannot call appointment in status '{Status}'.");

        Status = AppointmentStatus.Called;
    }

    public void Complete()
    {
        if (Status != AppointmentStatus.Called)
            throw new InvalidOperationException($"Cannot complete appointment in status '{Status}'.");

        Status = AppointmentStatus.Completed;
    }

    public void MarkNoShow()
    {
        if (Status is not (AppointmentStatus.Confirmed or AppointmentStatus.Called))
            throw new InvalidOperationException($"Cannot mark no-show in status '{Status}'.");

        Status = AppointmentStatus.NoShow;
    }
}