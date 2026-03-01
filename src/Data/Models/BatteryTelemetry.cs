namespace Data.Models;

using DateTime = System.DateTime;

public sealed record BatteryTelemetry(
    long BatteryTelemetryId,
    long VehicleId,
    DateTime TelemetryTimestamp,
    decimal? BatteryChargePercent,
    decimal? BatteryVoltageVolts,
    decimal? BatteryCurrentAmps,
    decimal? BatteryTemperatureCelsius,
    decimal? BatteryHealthPercent,
    decimal? RangeRemainingKm,
    string? ChargingStatus,
    int? EstimatedTimeToFullChargeMinutes,
    DateTime CreatedAt
);
