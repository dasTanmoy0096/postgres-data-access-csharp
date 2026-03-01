namespace Data.Models;

using DateTime = System.DateTime;

public sealed record SensorType(
    long SensorTypeId,
    string SensorTypeName,
    string SensorCategory,
    string? MeasurementUnit,
    string DataType,
    decimal? MinValue,
    decimal? MaxValue,
    string? Description,
    DateTime CreatedAt
);
