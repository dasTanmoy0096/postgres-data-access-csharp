namespace Data.Models;

using DateTime = System.DateTime;

public sealed record GpsTelemetry(
    long GpsTelemetryId,
    long VehicleId,
    DateTime GpsTimestamp,
    decimal Latitude,
    decimal Longitude,
    decimal? AltitudeMeters,
    decimal? SpeedKmh,
    decimal? HeadingDegrees,
    decimal? GpsAccuracyMeters,
    int? SatelliteCount,
    decimal? OdometerKm,
    DateTime CreatedAt
);
