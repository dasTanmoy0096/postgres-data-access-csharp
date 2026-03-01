namespace Data.Models;

using DateTime = System.DateTime;

public sealed record ChargingSession(
    long ChargingSessionId,
    long VehicleId,
    long? DriverId,
    DateTime SessionStartTimestamp,
    DateTime? SessionEndTimestamp,
    string? ChargingStationName,
    string? ChargingStationLocation,
    decimal? Latitude,
    decimal? Longitude,
    string? ChargerType,
    decimal? StartChargePercent,
    decimal? EndChargePercent,
    decimal? EnergyDeliveredKwh,
    decimal? ChargingRateKw,
    decimal? CostPerKwh,
    decimal? TotalCost,
    int? SessionDurationMinutes,
    string? PaymentMethod,
    string? ReceiptNumber,
    string? Notes,
    DateTime CreatedAt
);
