namespace Data.Models;

using DateTime = System.DateTime;

public sealed record DriverVehicleAssignment(
    long AssignmentId,
    long DriverId,
    long VehicleId,
    DateTime AssignmentStartTimestamp,
    DateTime? AssignmentEndTimestamp,
    bool IsPrimaryDriver,
    string? Notes,
    DateTime CreatedAt
);
