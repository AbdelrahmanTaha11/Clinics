using Clinics.Branches.Application.Doctors.DTOs;

namespace Clinics.Branches.Application.Doctors.Abstractions;

public interface IDoctorQueries
{
    Task<List<DoctorDto>> GetByClinicAsync(Guid clinicId, CancellationToken ct);
}
