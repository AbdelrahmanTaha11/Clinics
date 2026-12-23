using Clinics.Branches.Domain.Entities;

namespace Clinics.Branches.Application.Clinics;

public interface IClinicRepository
{
    Task<bool> ExistsAsync(string name, CancellationToken ct);
    void Add(Clinic clinic);
    Task SaveChangesAsync(CancellationToken ct);
}