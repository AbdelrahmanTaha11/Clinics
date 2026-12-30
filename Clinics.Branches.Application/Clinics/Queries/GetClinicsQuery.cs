using Clinics.Branches.Application.Clinics.DTOs;
using Clinics.Branches.Application.Clinics.Interfaces;

namespace Clinics.Branches.Application.Clinics.Queries;

public record GetClinicsQuery;

public class GetClinicsHandler(IClinicQueries queries)
{
    public Task<List<ClinicDto>> Handle(GetClinicsQuery query, CancellationToken ct)
    {
        return queries.GetAllAsync(ct);
    }
}