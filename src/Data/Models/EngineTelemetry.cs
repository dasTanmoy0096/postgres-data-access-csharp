namespace Data.Models;

using DateTime = System.DateTime;

public sealed record EngineTelemetry(
    long EngineTelemetryId,
    long VehicleId,
    DateTime TelemetryTimestamp,
    int? EngineRpm,
    decimal? EngineLoadPercent,
    decimal? CoolantTemperatureCelsius,
    decimal? OilPressureKpa,
    decimal? OilTemperatureCelsius,
    decimal? IntakeAirTemperatureCelsius,
    decimal? ThrottlePositionPercent,
    decimal? FuelPressureKpa,
    decimal? EngineRuntimeHours,
    DateTime CreatedAt
);
