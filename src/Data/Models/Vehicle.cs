namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record Vehicle(
    long VehicleId,
    long FleetId,
    long VehicleModelId,
    string VehicleIdentificationNumber,
    string? LicensePlate,
    string? RegistrationNumber,
    string? RegistrationCountry,
    DateOnly? RegistrationExpiryDate,
    DateOnly? PurchaseDate,
    decimal? PurchasePrice,
    decimal CurrentOdometerKm,
    decimal CurrentEngineHours,
    decimal? FuelTankCapacityLiters,
    decimal? BatteryCapacityKwh,
    string? Color,
    string Status,
    bool IsActive,
    DateOnly? DecommissionDate,
    string? DecommissionReason,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
