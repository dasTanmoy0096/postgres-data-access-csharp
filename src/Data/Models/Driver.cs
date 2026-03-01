namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record Driver(
    long DriverId,
    long OrganizationId,
    string DriverCode,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    string LicenseNumber,
    string? LicenseClass,
    string? LicenseIssuingCountry,
    DateOnly? LicenseExpiryDate,
    string? ContactPhone,
    string? ContactEmail,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? StateProvince,
    string? PostalCode,
    DateOnly? HireDate,
    DateOnly? TerminationDate,
    bool IsActive,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
