namespace Data.Models;

using DateTime = System.DateTime;

public sealed record Organization(
    long OrganizationId,
    string OrganizationName,
    string OrganizationCode,
    string? IndustryType,
    string? CountryCode,
    string Timezone,
    string? ContactEmail,
    string? ContactPhone,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? StateProvince,
    string? PostalCode,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
