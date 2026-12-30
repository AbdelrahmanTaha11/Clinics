using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Branches.Domain.Entities;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Repositories;

public class ClinicRepository(BranchesDbContext context) : IClinicRepository
{
    public Task<bool> ExistsAsync(string name, CancellationToken ct)
    {
        return context.Clinics.AnyAsync(c => c.Name == name, ct);
    }

    public void Add(Clinic clinic)
    {
        context.Clinics.Add(clinic);
    }

    public Task SaveChangesAsync(CancellationToken ct)
        => context.SaveChangesAsync(ct);

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct)
    {
        return context.Clinics.AnyAsync(c => c.Id == id, ct);
    }

}