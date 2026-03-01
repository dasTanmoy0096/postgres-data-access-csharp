namespace DataTests.Services;

using System.Collections.Generic;

using DataTests.Fixtures;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using DriverSafetyScore = Data.Models.DriverSafetyScore;
using DriverSafetyScoreRepository = Data.Services.DriverSafetyScoreRepository;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;

public sealed class DriverSafetyScoreRepositoryTests {
    private readonly long driverId;

    public DriverSafetyScoreRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnDriverSafetyScore_WhenIdExists() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            50, 1500.00m, 120.50m, 5, 3, 2, 8, 45,
            85.50m, 90.00m, 88.00m, 92.00m, 78.00m, 82.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        DriverSafetyScore? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SafetyScoreId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(new DateOnly(2026, 1, 1), found.EvaluationPeriodStart);
        Assert.Equal(new DateOnly(2026, 1, 31), found.EvaluationPeriodEnd);
        Assert.Equal(50, found.TotalTrips);
        Assert.Equal(1500.00m, found.TotalDistanceKm);
        Assert.Equal(120.50m, found.TotalDurationHours);
        Assert.Equal(5, found.HarshAccelerationCount);
        Assert.Equal(3, found.HarshBrakingCount);
        Assert.Equal(2, found.HarshCorneringCount);
        Assert.Equal(8, found.SpeedingCount);
        Assert.Equal(45, found.IdlingMinutes);
        Assert.Equal(85.50m, found.OverallScore);
        Assert.Equal(90.00m, found.AccelerationScore);
        Assert.Equal(88.00m, found.BrakingScore);
        Assert.Equal(92.00m, found.CorneringScore);
        Assert.Equal(78.00m, found.SpeedingScore);
        Assert.Equal(82.00m, found.EfficiencyScore);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            10, 500.00m, 40.00m, 1, 0, 0, 2, 15,
            75.00m, null, null, null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        DriverSafetyScore? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SafetyScoreId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(new DateOnly(2026, 1, 1), found.EvaluationPeriodStart);
        Assert.Equal(new DateOnly(2026, 1, 31), found.EvaluationPeriodEnd);
        Assert.Equal(10, found.TotalTrips);
        Assert.Equal(500.00m, found.TotalDistanceKm);
        Assert.Equal(40.00m, found.TotalDurationHours);
        Assert.Equal(1, found.HarshAccelerationCount);
        Assert.Equal(0, found.HarshBrakingCount);
        Assert.Equal(0, found.HarshCorneringCount);
        Assert.Equal(2, found.SpeedingCount);
        Assert.Equal(15, found.IdlingMinutes);
        Assert.Equal(75.00m, found.OverallScore);
        Assert.Null(found.AccelerationScore);
        Assert.Null(found.BrakingScore);
        Assert.Null(found.CorneringScore);
        Assert.Null(found.SpeedingScore);
        Assert.Null(found.EfficiencyScore);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            10, 500.00m, 40.00m, 1, 0, 0, 2, 15,
            75.00m, 78.00m, 74.00m, 80.00m, 68.00m, 72.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        List<DriverSafetyScore> scores = await repository.FindAllAsync();

        Assert.True(scores.Count >= 1);

        bool found = false;
        foreach (DriverSafetyScore score in scores) {
            if (score.SafetyScoreId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyDriverSafetyScore_WhenIdExists() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            10, 500.00m, 40.00m, 1, 0, 0, 2, 15,
            75.00m, 80.00m, 76.00m, 82.00m, 70.00m, 74.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        DriverSafetyScore updatedScore = new(
            insertedId, driverId, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28),
            75, 2200.00m, 180.00m, 2, 1, 0, 3, 30,
            92.00m, 88.00m, 85.00m, 90.00m, 80.00m, 82.00m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedScore);
        Assert.True(updateResult);

        DriverSafetyScore? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SafetyScoreId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(new DateOnly(2026, 2, 1), found.EvaluationPeriodStart);
        Assert.Equal(new DateOnly(2026, 2, 28), found.EvaluationPeriodEnd);
        Assert.Equal(75, found.TotalTrips);
        Assert.Equal(2200.00m, found.TotalDistanceKm);
        Assert.Equal(180.00m, found.TotalDurationHours);
        Assert.Equal(2, found.HarshAccelerationCount);
        Assert.Equal(1, found.HarshBrakingCount);
        Assert.Equal(0, found.HarshCorneringCount);
        Assert.Equal(3, found.SpeedingCount);
        Assert.Equal(30, found.IdlingMinutes);
        Assert.Equal(92.00m, found.OverallScore);
        Assert.Equal(88.00m, found.AccelerationScore);
        Assert.Equal(85.00m, found.BrakingScore);
        Assert.Equal(90.00m, found.CorneringScore);
        Assert.Equal(80.00m, found.SpeedingScore);
        Assert.Equal(82.00m, found.EfficiencyScore);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            10, 500.00m, 40.00m, 1, 0, 0, 2, 15,
            75.00m, 80.00m, 76.00m, 82.00m, 70.00m, 74.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        DriverSafetyScore updatedScore = new(
            insertedId, driverId, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31),
            60, 1800.00m, 150.00m, 3, 2, 1, 4, 25,
            88.00m, null, null, null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedScore);
        Assert.True(updateResult);

        DriverSafetyScore? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SafetyScoreId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(new DateOnly(2026, 3, 1), found.EvaluationPeriodStart);
        Assert.Equal(new DateOnly(2026, 3, 31), found.EvaluationPeriodEnd);
        Assert.Equal(60, found.TotalTrips);
        Assert.Equal(1800.00m, found.TotalDistanceKm);
        Assert.Equal(150.00m, found.TotalDurationHours);
        Assert.Equal(3, found.HarshAccelerationCount);
        Assert.Equal(2, found.HarshBrakingCount);
        Assert.Equal(1, found.HarshCorneringCount);
        Assert.Equal(4, found.SpeedingCount);
        Assert.Equal(25, found.IdlingMinutes);
        Assert.Equal(88.00m, found.OverallScore);
        Assert.Null(found.AccelerationScore);
        Assert.Null(found.BrakingScore);
        Assert.Null(found.CorneringScore);
        Assert.Null(found.SpeedingScore);
        Assert.Null(found.EfficiencyScore);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverSafetyScoreRepository repository = new();
        DriverSafetyScore nonExistent = new(
            long.MaxValue, long.MaxValue, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            0, 0.00m, 0.00m, 0, 0, 0, 0, 0,
            0.00m, 50.00m, 50.00m, 50.00m, 50.00m, 50.00m,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveDriverSafetyScore_WhenIdExists() {
        DriverSafetyScoreRepository repository = new();

        DriverSafetyScore testScore = new(
            0L, driverId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31),
            10, 500.00m, 40.00m, 1, 0, 0, 2, 15,
            75.00m, 82.00m, 79.00m, 84.00m, 71.00m, 76.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testScore);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        DriverSafetyScore? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverSafetyScoreRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
