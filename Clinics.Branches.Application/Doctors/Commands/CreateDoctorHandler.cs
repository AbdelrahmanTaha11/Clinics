
using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Domain.Entities;
using Clinics.Shared;

namespace Clinics.Branches.Application.Doctors.Commands;

public class CreateDoctorHandler(
    IDoctorRepository doctorRepository,
    IClinicRepository clinicRepository)
{
    public async Task<Result<Guid>> Handle(CreateDoctorCommand command, CancellationToken ct)
    {
        if (command.ClinicId == Guid.Empty)
            return Result<Guid>.Failure("Clinic is required.");

        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 3)
            return Result<Guid>.Failure("Doctor name must be at least 3 characters.");

        if (string.IsNullOrWhiteSpace(command.Specialty))
            return Result<Guid>.Failure("Specialty is required.");

        if (command.AverageVisitMinutes is < 5 or > 180)
            return Result<Guid>.Failure("Average visit minutes must be between 5 and 180.");

        if (!await clinicRepository.ExistsByIdAsync(command.ClinicId, ct))
            return Result<Guid>.Failure("Clinic not found.");

        var doctor = new Doctor(
            command.ClinicId,
            command.Name.Trim(),
            command.Specialty.Trim(),
            command.AverageVisitMinutes);

        doctorRepository.Add(doctor);
        await doctorRepository.SaveChangesAsync(ct);

        return Result<Guid>.Success(doctor.Id);
    }
}