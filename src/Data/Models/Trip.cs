namespace Data.Models;

using DateTime = System.DateTime;

public sealed record Trip(
    long TripId,
    long VehicleId,
    long? DriverId,
    DateTime TripStartTimestamp,
    DateTime? TripEndTimestamp,
    decimal? StartLatitude,
    decimal? StartLongitude,
    decimal? EndLatitude,
    decimal? EndLongitude,
    decimal? StartOdometerKm,
    decimal? EndOdometerKm,
    decimal? TotalDistanceKm,
    int? TotalDurationMinutes,
    decimal? AverageSpeedKmh,
    decimal? MaxSpeedKmh,
    int? IdleTimeMinutes,
    decimal? FuelConsumedLiters,
    decimal? EnergyConsumedKwh,
    string? TripPurpose,
    string TripStatus,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
