using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Application.Doctors.DTOs;
using Clinics.Branches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Queries;

public class DoctorQueries(BranchesDbContext context) : IDoctorQueries
{
    public Task<List<DoctorDto>> GetByClinicAsync(Guid clinicId, CancellationToken ct)
    {
        return context.Doctors
            .AsNoTracking()
            .Where(d => d.ClinicId == clinicId)
            .OrderBy(d => d.Name)
            .Select(d => new DoctorDto(
                d.Id,
                d.ClinicId,
                d.Name,
                d.Specialty,
                d.AverageVisitMinutes))
            .ToListAsync(ct);
    }
}