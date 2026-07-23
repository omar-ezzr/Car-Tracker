using CarTracker.Domain.Common;

namespace CarTracker.Domain.Tenants;

public sealed class Tenant : Entity
{
    private Tenant()
    {
    }

    public Tenant(Guid id, string name)
        : base(id)
    {
        SetName(name);
        CreatedAtUtc = DateTime.UtcNow;
        IsActive = true;
    }

    public string Name { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public void Rename(string name)
    {
        SetName(name);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tenant name is required.", nameof(name));
        }

        name = name.Trim();

        if (name.Length > 200)
        {
            throw new ArgumentException(
                "Tenant name cannot exceed 200 characters.",
                nameof(name));
        }

        Name = name;
    }
}