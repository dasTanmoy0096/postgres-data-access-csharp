namespace Data.Models;

using DateTime = System.DateTime;

public sealed record UserSession(
    long SessionId,
    long UserId,
    string SessionToken,
    DateTime LoginTimestamp,
    DateTime? LogoutTimestamp,
    string? IpAddress,
    string? UserAgent,
    bool IsActive,
    DateTime CreatedAt
);
