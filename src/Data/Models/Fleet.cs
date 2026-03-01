namespace Data.Models;

using DateTime = System.DateTime;

public sealed record Fleet(
    long FleetId,
    long OrganizationId,
    string FleetName,
    string FleetCode,
    string? FleetType,
    string? Description,
    string? ManagerName,
    string? ManagerEmail,
    string? ManagerPhone,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
