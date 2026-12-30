using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Application.Doctors.DTOs;

namespace Clinics.Branches.Application.Doctors.Queries;

public record GetDoctorsByClinicQuery(Guid ClinicId);

public class GetDoctorsByClinicHandler(IDoctorQueries queries)
{
    public Task<List<DoctorDto>> Handle(GetDoctorsByClinicQuery query, CancellationToken ct)
    {
        return queries.GetByClinicAsync(query.ClinicId, ct);
    }
}