namespace Clinics.Branches.Domain.Entities;

public class Doctor
{
    public Guid Id { get; private set; }
    public Guid ClinicId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Specialty { get; private set; } = string.Empty;
    public int AverageVisitMinutes { get; private set; }

    private Doctor() { } 

    public Doctor(Guid clinicId, string name, string specialty, int averageVisitMinutes)
    {
        if (clinicId == Guid.Empty)
            throw new ArgumentException("Clinic is required.", nameof(clinicId));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(specialty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(averageVisitMinutes);

        Id = Guid.NewGuid();
        ClinicId = clinicId;
        Name = name;
        Specialty = specialty;
        AverageVisitMinutes = averageVisitMinutes;
    }
}