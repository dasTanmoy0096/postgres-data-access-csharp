namespace Data.Models;

using DateTime = System.DateTime;

public sealed record GeofenceEvent(
    long GeofenceEventId,
    long VehicleId,
    long GeofenceId,
    string EventType,
    DateTime EventTimestamp,
    decimal Latitude,
    decimal Longitude,
    decimal? SpeedKmh,
    DateTime CreatedAt
);
