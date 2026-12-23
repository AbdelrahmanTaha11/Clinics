namespace Clinics.Branches.Domain.Entities;

public class Clinic
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;

    private Clinic() { }
    public Clinic(string name, string address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);

        Id = Guid.NewGuid();
        Name = name;
        Address = address;
    }
}