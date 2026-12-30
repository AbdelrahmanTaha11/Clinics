using Clinics.Branches.Application.Clinics.DTOs;
using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Queries;

public class ClinicQueries(BranchesDbContext context) : IClinicQueries
{
    public Task<List<ClinicDto>> GetAllAsync(CancellationToken ct)
    {
        return context.Clinics
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ClinicDto(c.Id, c.Name, c.Address))
            .ToListAsync(ct);
    }

    public Task<ClinicDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return context.Clinics
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClinicDto(c.Id, c.Name, c.Address))
            .FirstOrDefaultAsync(ct);
    }
}