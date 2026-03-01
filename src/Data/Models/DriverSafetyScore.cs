namespace Data.Models;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;

public sealed record DriverSafetyScore(
    long SafetyScoreId,
    long DriverId,
    DateOnly EvaluationPeriodStart,
    DateOnly EvaluationPeriodEnd,
    int TotalTrips,
    decimal TotalDistanceKm,
    decimal TotalDurationHours,
    int HarshAccelerationCount,
    int HarshBrakingCount,
    int HarshCorneringCount,
    int SpeedingCount,
    int IdlingMinutes,
    decimal OverallScore,
    decimal? AccelerationScore,
    decimal? BrakingScore,
    decimal? CorneringScore,
    decimal? SpeedingScore,
    decimal? EfficiencyScore,
    DateTime CreatedAt
);
