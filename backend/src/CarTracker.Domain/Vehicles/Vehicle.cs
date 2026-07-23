using CarTracker.Domain.Common;

namespace CarTracker.Domain.Vehicles;

public sealed class Vehicle : Entity
{
    private Vehicle()
    {
    }

    public Vehicle(
        Guid id,
        Guid tenantId,
        string registrationNumber,
        string? vin,
        string? make,
        string? model,
        int? year)
        : base(id)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant ID cannot be empty.",
                nameof(tenantId));
        }

        TenantId = tenantId;

        SetRegistrationNumber(registrationNumber);
        SetVin(vin);
        SetMake(make);
        SetModel(model);
        SetYear(year);

        Status = VehicleStatus.Active;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid TenantId { get; private set; }

    public string RegistrationNumber { get; private set; } = string.Empty;

    public string? Vin { get; private set; }

    public string? Make { get; private set; }

    public string? Model { get; private set; }

    public int? Year { get; private set; }

    public VehicleStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public void UpdateDetails(
        string registrationNumber,
        string? vin,
        string? make,
        string? model,
        int? year)
    {
        SetRegistrationNumber(registrationNumber);
        SetVin(vin);
        SetMake(make);
        SetModel(model);
        SetYear(year);
    }

    public void ChangeStatus(VehicleStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status),
                "Vehicle status is invalid.");
        }

        Status = status;
    }

    private void SetRegistrationNumber(string registrationNumber)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
        {
            throw new ArgumentException(
                "Registration number is required.",
                nameof(registrationNumber));
        }

        registrationNumber = registrationNumber.Trim().ToUpperInvariant();

        if (registrationNumber.Length > 50)
        {
            throw new ArgumentException(
                "Registration number cannot exceed 50 characters.",
                nameof(registrationNumber));
        }

        RegistrationNumber = registrationNumber;
    }

    private void SetVin(string? vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
        {
            Vin = null;
            return;
        }

        vin = vin.Trim().ToUpperInvariant();

        if (vin.Length != 17)
        {
            throw new ArgumentException(
                "VIN must contain exactly 17 characters.",
                nameof(vin));
        }

        Vin = vin;
    }

    private void SetMake(string? make)
    {
        Make = NormalizeOptionalText(make, 100, nameof(make));
    }

    private void SetModel(string? model)
    {
        Model = NormalizeOptionalText(model, 100, nameof(model));
    }

    private static string? NormalizeOptionalText(
        string? value,
        int maximumLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        value = value.Trim();

        if (value.Length > maximumLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maximumLength} characters.",
                parameterName);
        }

        return value;
    }

    private void SetYear(int? year)
    {
        if (year is null)
        {
            Year = null;
            return;
        }

        var maximumYear = DateTime.UtcNow.Year + 1;

        if (year < 1886 || year > maximumYear)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year),
                $"Vehicle year must be between 1886 and {maximumYear}.");
        }

        Year = year;
    }
}