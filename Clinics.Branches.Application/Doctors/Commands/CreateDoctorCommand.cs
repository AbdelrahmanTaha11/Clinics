namespace Clinics.Branches.Application.Doctors.Commands;

public record CreateDoctorCommand(
    Guid ClinicId,
    string Name,
    string Specialty,
    int AverageVisitMinutes);