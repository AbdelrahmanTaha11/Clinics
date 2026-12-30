namespace Clinics.Branches.Application.Clinics;

public interface IClinicQueries
{
    Task<List<ClinicDto>> GetAllAsync(CancellationToken ct);
    Task<ClinicDto?> GetByIdAsync(Guid id, CancellationToken ct);
}