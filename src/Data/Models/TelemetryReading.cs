namespace Data.Models;

using DateTime = System.DateTime;

public sealed record TelemetryReading(
    long TelemetryReadingId,
    long VehicleSensorId,
    DateTime ReadingTimestamp,
    decimal ReadingValue,
    decimal? ReadingQualityScore,
    bool IsAnomaly,
    string? AnomalyReason,
    DateTime CreatedAt
);
