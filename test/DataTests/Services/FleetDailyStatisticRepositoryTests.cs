namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using FleetDailyStatistic = Data.Models.FleetDailyStatistic;
using FleetDailyStatisticRepository = Data.Services.FleetDailyStatisticRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class FleetDailyStatisticRepositoryTests {
    private readonly long fleetId;

    public FleetDailyStatisticRepositoryTests(TestDataFixture testDataFixture) {
        fleetId = testDataFixture.GetFleetId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnFleetDailyStatistic_WhenIdExists() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 1, 2),
            10, 25, 1500.00m, 120.50m, 500.00m, 45.00m, 75.50m, 8.50m, 2500.00m, 3000.00m,
            3, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        FleetDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(new DateOnly(2025, 1, 2), found.StatisticDate);
        Assert.Equal(10, found.ActiveVehicleCount);
        Assert.Equal(25, found.TotalTrips);
        Assert.Equal(1500.00m, found.TotalDistanceKm);
        Assert.Equal(120.50m, found.TotalDurationHours);
        Assert.Equal(500.00m, found.TotalFuelConsumedLiters);
        Assert.Equal(45.00m, found.TotalEnergyConsumedKwh);
        Assert.Equal(75.50m, found.AverageFleetUtilizationPercent);
        Assert.Equal(8.50m, found.AverageFuelEconomyKmpl);
        Assert.Equal(2500.00m, found.TotalMaintenanceCost);
        Assert.Equal(3000.00m, found.TotalFuelCost);
        Assert.Equal(3, found.TotalAlertCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        FleetDailyStatisticRepository repository = new();
        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 6, 15),
            8, 20, 1200.00m, 95.00m, null, null, null, null, null, null,
            4, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        FleetDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(new DateOnly(2025, 6, 15), found.StatisticDate);
        Assert.Equal(8, found.ActiveVehicleCount);
        Assert.Equal(20, found.TotalTrips);
        Assert.Equal(1200.00m, found.TotalDistanceKm);
        Assert.Equal(95.00m, found.TotalDurationHours);
        Assert.Null(found.TotalFuelConsumedLiters);
        Assert.Null(found.TotalEnergyConsumedKwh);
        Assert.Null(found.AverageFleetUtilizationPercent);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.TotalMaintenanceCost);
        Assert.Null(found.TotalFuelCost);
        Assert.Equal(4, found.TotalAlertCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 1, 3),
            5, 10, 800.00m, 60.00m, 280.00m, 20.00m, 60.00m, 7.00m, 1200.00m, 1800.00m,
            1, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        List<FleetDailyStatistic> stats = await repository.FindAllAsync();

        Assert.True(stats.Count >= 1);

        bool found = false;
        foreach (FleetDailyStatistic stat in stats) {
            if (stat.StatisticId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyFleetDailyStatistic_WhenIdExists() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 1, 4),
            5, 10, 800.00m, 60.00m, 300.00m, 25.00m, 65.00m, 7.50m, 1500.00m, 2000.00m,
            1, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        FleetDailyStatistic updatedStat = new(
            insertedId, fleetId, new DateOnly(2025, 1, 14),
            15, 40, 2500.00m, 200.00m, 800.00m, 50.00m, 82.00m, 9.20m, 3500.00m, 4000.00m,
            5, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedStat);
        Assert.True(updateResult);

        FleetDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(new DateOnly(2025, 1, 14), found.StatisticDate);
        Assert.Equal(15, found.ActiveVehicleCount);
        Assert.Equal(40, found.TotalTrips);
        Assert.Equal(2500.00m, found.TotalDistanceKm);
        Assert.Equal(200.00m, found.TotalDurationHours);
        Assert.Equal(800.00m, found.TotalFuelConsumedLiters);
        Assert.Equal(50.00m, found.TotalEnergyConsumedKwh);
        Assert.Equal(82.00m, found.AverageFleetUtilizationPercent);
        Assert.Equal(9.20m, found.AverageFuelEconomyKmpl);
        Assert.Equal(3500.00m, found.TotalMaintenanceCost);
        Assert.Equal(4000.00m, found.TotalFuelCost);
        Assert.Equal(5, found.TotalAlertCount);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 1, 6),
            5, 10, 800.00m, 60.00m, 300.00m, 25.00m, 65.00m, 7.50m, 1500.00m, 2000.00m,
            1, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        FleetDailyStatistic updatedStat = new(
            insertedId, fleetId, new DateOnly(2025, 1, 16),
            20, 50, 3000.00m, 250.00m, null, null, null, null, null, null,
            7, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedStat);
        Assert.True(updateResult);

        FleetDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(new DateOnly(2025, 1, 16), found.StatisticDate);
        Assert.Equal(20, found.ActiveVehicleCount);
        Assert.Equal(50, found.TotalTrips);
        Assert.Equal(3000.00m, found.TotalDistanceKm);
        Assert.Equal(250.00m, found.TotalDurationHours);
        Assert.Null(found.TotalFuelConsumedLiters);
        Assert.Null(found.TotalEnergyConsumedKwh);
        Assert.Null(found.AverageFleetUtilizationPercent);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.TotalMaintenanceCost);
        Assert.Null(found.TotalFuelCost);
        Assert.Equal(7, found.TotalAlertCount);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FleetDailyStatisticRepository repository = new();
        FleetDailyStatistic nonExistent = new(
            long.MaxValue, long.MaxValue, new DateOnly(2026, 1, 1),
            0, 0, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m,
            0, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveFleetDailyStatistic_WhenIdExists() {
        FleetDailyStatisticRepository repository = new();

        FleetDailyStatistic testStat = new(
            0L, fleetId, new DateOnly(2025, 1, 5),
            5, 10, 800.00m, 60.00m, 350.00m, 30.00m, 70.00m, 8.00m, 1800.00m, 2200.00m,
            1, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        FleetDailyStatistic? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FleetDailyStatisticRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
