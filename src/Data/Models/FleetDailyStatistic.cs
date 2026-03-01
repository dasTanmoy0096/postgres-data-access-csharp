namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record FleetDailyStatistic(
    long StatisticId,
    long FleetId,
    DateOnly StatisticDate,
    int ActiveVehicleCount,
    int TotalTrips,
    decimal TotalDistanceKm,
    decimal TotalDurationHours,
    decimal? TotalFuelConsumedLiters,
    decimal? TotalEnergyConsumedKwh,
    decimal? AverageFleetUtilizationPercent,
    decimal? AverageFuelEconomyKmpl,
    decimal? TotalMaintenanceCost,
    decimal? TotalFuelCost,
    int TotalAlertCount,
    DateTime CreatedAt
);
