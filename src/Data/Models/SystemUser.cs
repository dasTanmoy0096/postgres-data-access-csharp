namespace Data.Models;

using DateTime = System.DateTime;

public sealed record SystemUser(
    long UserId,
    long OrganizationId,
    string Username,
    string Email,
    string PasswordHash,
    string FirstName,
    string LastName,
    string Role,
    string? ContactPhone,
    bool IsActive,
    DateTime? LastLoginTimestamp,
    int FailedLoginAttempts,
    DateTime? AccountLockedUntil,
    DateTime? PasswordLastChanged,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
