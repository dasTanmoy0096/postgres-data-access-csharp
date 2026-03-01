namespace Data.Models;

using DateTime = System.DateTime;

public sealed record MaintenanceType(
    long MaintenanceTypeId,
    string MaintenanceTypeName,
    string MaintenanceCategory,
    int? TypicalIntervalKm,
    int? TypicalIntervalMonths,
    decimal? TypicalCostEstimate,
    string? Description,
    DateTime CreatedAt
);
