namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record VehicleSensor(
    long VehicleSensorId,
    long VehicleId,
    long SensorTypeId,
    string? SensorSerialNumber,
    string? SensorManufacturer,
    string? SensorModel,
    DateOnly? InstallationDate,
    DateOnly? CalibrationDate,
    DateOnly? NextCalibrationDate,
    decimal? SamplingRateHz,
    bool IsActive,
    DateOnly? DeactivationDate,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
