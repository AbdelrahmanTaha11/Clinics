using Clinics.Branches.Domain.Entities;

namespace Clinics.Branches.Application.Doctors.Abstractions;

public interface IDoctorRepository
{
    void Add(Doctor doctor);
    Task SaveChangesAsync(CancellationToken ct);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct);
}