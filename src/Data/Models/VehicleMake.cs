namespace Data.Models;

using DateTime = System.DateTime;

public sealed record VehicleMake(
    long VehicleMakeId,
    string MakeName,
    string? CountryOfOrigin,
    DateTime CreatedAt
);
