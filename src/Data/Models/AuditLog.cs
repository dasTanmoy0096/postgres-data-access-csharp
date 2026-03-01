namespace Data.Models;

using DateTime = System.DateTime;

public sealed record AuditLog(
    long AuditLogId,
    long? UserId,
    string ActionType,
    DateTime ActionTimestamp,
    string? EntityType,
    long? EntityId,
    string? ActionDescription,
    string? OldValues,
    string? NewValues,
    string? IpAddress,
    string? UserAgent,
    string Status,
    string? ErrorMessage,
    DateTime CreatedAt
);
