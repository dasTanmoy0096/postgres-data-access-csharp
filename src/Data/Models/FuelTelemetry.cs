namespace Data.Models;

using DateTime = System.DateTime;

public sealed record FuelTelemetry(
    long FuelTelemetryId,
    long VehicleId,
    DateTime TelemetryTimestamp,
    decimal? FuelLevelLiters,
    decimal? FuelLevelPercent,
    decimal? FuelRateLitersPerHour,
    decimal? InstantaneousFuelEconomyKmpl,
    decimal? AverageFuelEconomyKmpl,
    decimal? DistanceToEmptyKm,
    DateTime CreatedAt
);
