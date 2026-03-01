namespace Data.Models;

using DateTime = System.DateTime;

public sealed record TripWaypoint(
    long WaypointId,
    long TripId,
    DateTime WaypointTimestamp,
    int WaypointSequence,
    decimal Latitude,
    decimal Longitude,
    decimal? SpeedKmh,
    decimal? HeadingDegrees,
    decimal? OdometerKm,
    DateTime CreatedAt
);
