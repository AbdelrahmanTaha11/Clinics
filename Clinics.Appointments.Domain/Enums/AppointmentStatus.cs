namespace Clinics.Appointments.Domain.Enums;

public enum AppointmentStatus
{
    Pending = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Called = 4,
    Completed = 5,
    Cancelled = 6,
    NoShow = 7
}