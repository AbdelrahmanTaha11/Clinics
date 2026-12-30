namespace Clinics.Branches.Application.Clinics;

public record GetClinicsQuery;

public class GetClinicsHandler(IClinicQueries queries)
{
    public Task<List<ClinicDto>> Handle(GetClinicsQuery query, CancellationToken ct)
    {
        return queries.GetAllAsync(ct);
    }
}