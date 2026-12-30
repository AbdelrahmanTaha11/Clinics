using Clinics.Branches.Application.Clinics.DTOs;

namespace Clinics.Branches.Application.Clinics.Interfaces;

public interface IClinicQueries
{
    Task<List<ClinicDto>> GetAllAsync(CancellationToken ct);
    Task<ClinicDto?> GetByIdAsync(Guid id, CancellationToken ct);
}