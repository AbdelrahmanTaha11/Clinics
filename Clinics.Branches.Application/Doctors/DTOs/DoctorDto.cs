namespace Clinics.Branches.Application.Doctors.DTOs;

public record DoctorDto(
    Guid Id,
    Guid ClinicId,
    string Name,
    string Specialty,
    int AverageVisitMinutes);