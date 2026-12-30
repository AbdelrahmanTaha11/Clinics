using Clinics.Branches.Domain.Entities;

namespace Clinics.Branches.Application.Clinics.Interfaces;

public interface IClinicRepository
{
    Task<bool> ExistsAsync(string name, CancellationToken ct);
    void Add(Clinic clinic);
    Task SaveChangesAsync(CancellationToken ct);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct);
}