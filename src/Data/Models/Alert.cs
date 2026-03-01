namespace Data.Models;

using DateTime = System.DateTime;

public sealed record Alert(
    long AlertId,
    long AlertRuleId,
    long VehicleId,
    long? DriverId,
    DateTime AlertTimestamp,
    string SeverityLevel,
    string AlertMessage,
    string? AlertDetails,
    decimal? Latitude,
    decimal? Longitude,
    decimal? OdometerKm,
    bool IsAcknowledged,
    string? AcknowledgedBy,
    DateTime? AcknowledgedAt,
    string? ResolutionNotes,
    DateTime CreatedAt
);
