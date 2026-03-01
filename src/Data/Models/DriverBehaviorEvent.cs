namespace Data.Models;

using DateTime = System.DateTime;

public sealed record DriverBehaviorEvent(
    long BehaviorEventId,
    long TripId,
    long DriverId,
    DateTime EventTimestamp,
    string EventType,
    string SeverityLevel,
    decimal? Latitude,
    decimal? Longitude,
    decimal? SpeedKmh,
    decimal? AccelerationG,
    int? EventDurationSeconds,
    string? EventDetails,
    DateTime CreatedAt
);
