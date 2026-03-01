namespace Data.Models;

using DateTime = System.DateTime;

public sealed record VehicleModel(
    long VehicleModelId,
    long VehicleMakeId,
    string ModelName,
    int ModelYear,
    string VehicleType,
    string? FuelType,
    decimal? EngineCapacityLiters,
    string? TransmissionType,
    string? Drivetrain,
    int? SeatingCapacity,
    decimal? CargoCapacityCubicMeters,
    decimal? GrossVehicleWeightKg,
    DateTime CreatedAt
);
