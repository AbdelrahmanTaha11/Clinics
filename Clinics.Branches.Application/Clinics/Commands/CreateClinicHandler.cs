using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Branches.Domain.Entities;
using Clinics.Shared;

namespace Clinics.Branches.Application.Clinics.Commands;

public class CreateClinicHandler(IClinicRepository repository)
{
    public async Task<Result<Guid>> Handle(CreateClinicCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || string.IsNullOrWhiteSpace(command.Address))
            return Result<Guid>.Failure("Name and address are required.");

        if (await repository.ExistsAsync(command.Name, ct))
            return Result<Guid>.Failure("Clinic already exists.");

        var clinic = new Clinic(command.Name, command.Address);
        repository.Add(clinic);
        await repository.SaveChangesAsync(ct);

        return Result<Guid>.Success(clinic.Id);
    }
}