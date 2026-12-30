using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Domain.Entities;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Clinics.Branches.Infrastructure.Repositories;

public class DoctorRepository(BranchesDbContext context) : IDoctorRepository
{
    public void Add(Doctor doctor)
    {
        context.Doctors.Add(doctor);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        return context.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct)
    {
        return context.Doctors.AnyAsync(d => d.Id == id, ct);
    }
}