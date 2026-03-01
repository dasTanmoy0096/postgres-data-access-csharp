namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record VehicleDailyStatistic(
    long StatisticId,
    long VehicleId,
    DateOnly StatisticDate,
    int TotalTrips,
    decimal TotalDistanceKm,
    int TotalDurationMinutes,
    int TotalIdleTimeMinutes,
    decimal? TotalFuelConsumedLiters,
    decimal? TotalEnergyConsumedKwh,
    decimal? AverageSpeedKmh,
    decimal? MaxSpeedKmh,
    decimal? AverageFuelEconomyKmpl,
    decimal? EngineRuntimeHours,
    int AlertCount,
    int DtcCount,
    DateTime CreatedAt
);
