namespace Data.Models;

using DateTime = System.DateTime;

public sealed record Geofence(
    long GeofenceId,
    long OrganizationId,
    string GeofenceName,
    string GeofenceType,
    decimal? CenterLatitude,
    decimal? CenterLongitude,
    decimal? RadiusMeters,
    string? PolygonCoordinates,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
