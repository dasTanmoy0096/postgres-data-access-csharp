namespace Data.Models;

using DateTime = System.DateTime;

public sealed record DiagnosticTroubleCode(
    long DtcId,
    long VehicleId,
    string DtcCode,
    string? DtcDescription,
    string? DtcSeverity,
    DateTime OccurrenceTimestamp,
    DateTime? ClearedTimestamp,
    bool IsActive,
    decimal? OdometerAtOccurrenceKm,
    DateTime CreatedAt
);
