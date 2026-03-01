namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record MaintenanceRecord(
    long MaintenanceRecordId,
    long VehicleId,
    long MaintenanceTypeId,
    DateOnly? ScheduledDate,
    DateOnly? CompletedDate,
    decimal? OdometerAtServiceKm,
    decimal? EngineHoursAtService,
    string? ServiceProviderName,
    string? ServiceProviderContact,
    decimal? LaborCost,
    decimal? PartsCost,
    decimal? TotalCost,
    string? ServiceDescription,
    string? PartsReplaced,
    decimal? NextServiceDueKm,
    DateOnly? NextServiceDueDate,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
