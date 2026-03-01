namespace Data.Models;

using DateTime = System.DateTime;

public sealed record FuelTransaction(
    long FuelTransactionId,
    long VehicleId,
    long? DriverId,
    DateTime TransactionTimestamp,
    string FuelType,
    decimal QuantityLiters,
    decimal? PricePerLiter,
    decimal? TotalCost,
    decimal? OdometerKm,
    bool IsFullTank,
    string? FuelStationName,
    string? FuelStationLocation,
    decimal? Latitude,
    decimal? Longitude,
    string? PaymentMethod,
    string? ReceiptNumber,
    string? Notes,
    DateTime CreatedAt
);
