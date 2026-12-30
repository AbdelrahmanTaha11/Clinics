using Clinics.Branches.Application.Clinics.DTOs;
using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Shared;

namespace Clinics.Branches.Application.Clinics.Queries;

public record GetClinicByIdQuery(Guid Id);

public class GetClinicByIdHandler(IClinicQueries queries)
{
    public async Task<Result<ClinicDto>> Handle(GetClinicByIdQuery query, CancellationToken ct)
    {
        var clinic = await queries.GetByIdAsync(query.Id, ct);

        if (clinic is null)
            return Result<ClinicDto>.Failure("Clinic not found.");

        return Result<ClinicDto>.Success(clinic);
    }
}