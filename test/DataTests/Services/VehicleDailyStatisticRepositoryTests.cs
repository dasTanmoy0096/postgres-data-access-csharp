namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using VehicleDailyStatistic = Data.Models.VehicleDailyStatistic;
using VehicleDailyStatisticRepository = Data.Services.VehicleDailyStatisticRepository;

public sealed class VehicleDailyStatisticRepositoryTests {
    private readonly long vehicleId;

    public VehicleDailyStatisticRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnVehicleDailyStatistic_WhenIdExists() {
        VehicleDailyStatisticRepository repository = new();

        DateOnly statDate = new(2025, 1, 2);
        VehicleDailyStatistic testStat = new(
            0L, vehicleId, statDate,
            10, 250.00m, 360, 45,
            30.00m, 12.50m, 41.67m, 110.00m, 8.33m,
            6.00m, 3, 0, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        VehicleDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(statDate, found.StatisticDate);
        Assert.Equal(10, found.TotalTrips);
        Assert.Equal(250.00m, found.TotalDistanceKm);
        Assert.Equal(360, found.TotalDurationMinutes);
        Assert.Equal(45, found.TotalIdleTimeMinutes);
        Assert.Equal(30.00m, found.TotalFuelConsumedLiters);
        Assert.Equal(12.50m, found.TotalEnergyConsumedKwh);
        Assert.Equal(41.67m, found.AverageSpeedKmh);
        Assert.Equal(110.00m, found.MaxSpeedKmh);
        Assert.Equal(8.33m, found.AverageFuelEconomyKmpl);
        Assert.Equal(6.00m, found.EngineRuntimeHours);
        Assert.Equal(3, found.AlertCount);
        Assert.Equal(0, found.DtcCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        VehicleDailyStatisticRepository repository = new();
        VehicleDailyStatistic testStat = new(
            0L, vehicleId, new DateOnly(2025, 6, 15),
            7, 185.00m, 240, 35,
            null, null, null, null, null,
            null, 3, 1, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        VehicleDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(new DateOnly(2025, 6, 15), found.StatisticDate);
        Assert.Equal(7, found.TotalTrips);
        Assert.Equal(185.00m, found.TotalDistanceKm);
        Assert.Equal(240, found.TotalDurationMinutes);
        Assert.Equal(35, found.TotalIdleTimeMinutes);
        Assert.Null(found.TotalFuelConsumedLiters);
        Assert.Null(found.TotalEnergyConsumedKwh);
        Assert.Null(found.AverageSpeedKmh);
        Assert.Null(found.MaxSpeedKmh);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.EngineRuntimeHours);
        Assert.Equal(3, found.AlertCount);
        Assert.Equal(1, found.DtcCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        VehicleDailyStatisticRepository repository = new();

        VehicleDailyStatistic? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        VehicleDailyStatisticRepository repository = new();

        VehicleDailyStatistic testStat = new(
            0L, vehicleId, new DateOnly(2025, 1, 3),
            1, 10.00m, 30, 5,
            2.00m, 1.00m, 20.00m, 35.00m, 5.00m,
            0.80m, 0, 0, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        List<VehicleDailyStatistic> stats = await repository.FindAllAsync();

        Assert.True(stats.Count >= 1);

        bool found = false;
        foreach (VehicleDailyStatistic vehicleDailyStatistic in stats) {
            if (vehicleDailyStatistic.StatisticId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyVehicleDailyStatistic_WhenIdExists() {
        VehicleDailyStatisticRepository repository = new();

        DateOnly statDate = new(2025, 1, 4);
        VehicleDailyStatistic testStat = new(
            0L, vehicleId, statDate,
            5, 100.00m, 120, 20,
            10.00m, 4.00m, 50.00m, 80.00m, 10.00m,
            2.00m, 1, 0, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        VehicleDailyStatistic updatedStat = new(
            insertedId, vehicleId, statDate,
            12, 300.00m, 400, 60,
            25.00m, 5.00m, 45.00m, 120.00m, 12.00m,
            6.67m, 5, 2, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedStat);
        Assert.True(updateResult);

        VehicleDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(statDate, found.StatisticDate);
        Assert.Equal(12, found.TotalTrips);
        Assert.Equal(300.00m, found.TotalDistanceKm);
        Assert.Equal(400, found.TotalDurationMinutes);
        Assert.Equal(60, found.TotalIdleTimeMinutes);
        Assert.Equal(25.00m, found.TotalFuelConsumedLiters);
        Assert.Equal(5.00m, found.TotalEnergyConsumedKwh);
        Assert.Equal(45.00m, found.AverageSpeedKmh);
        Assert.Equal(120.00m, found.MaxSpeedKmh);
        Assert.Equal(12.00m, found.AverageFuelEconomyKmpl);
        Assert.Equal(6.67m, found.EngineRuntimeHours);
        Assert.Equal(5, found.AlertCount);
        Assert.Equal(2, found.DtcCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        VehicleDailyStatisticRepository repository = new();

        DateOnly statDate = new(2025, 1, 6);
        VehicleDailyStatistic testStat = new(
            0L, vehicleId, statDate,
            5, 100.00m, 120, 20,
            10.00m, 4.00m, 50.00m, 80.00m, 10.00m,
            2.00m, 1, 0, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        VehicleDailyStatistic updatedStat = new(
            insertedId, vehicleId, statDate,
            15, 350.00m, 500, 75,
            null, null, null, null, null,
            null, 8, 3, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedStat);
        Assert.True(updateResult);

        VehicleDailyStatistic? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.StatisticId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(statDate, found.StatisticDate);
        Assert.Equal(15, found.TotalTrips);
        Assert.Equal(350.00m, found.TotalDistanceKm);
        Assert.Equal(500, found.TotalDurationMinutes);
        Assert.Equal(75, found.TotalIdleTimeMinutes);
        Assert.Null(found.TotalFuelConsumedLiters);
        Assert.Null(found.TotalEnergyConsumedKwh);
        Assert.Null(found.AverageSpeedKmh);
        Assert.Null(found.MaxSpeedKmh);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.EngineRuntimeHours);
        Assert.Equal(8, found.AlertCount);
        Assert.Equal(3, found.DtcCount);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleDailyStatisticRepository repository = new();
        VehicleDailyStatistic nonExistent = new(
            long.MaxValue, long.MaxValue, DateOnly.FromDateTime(DateTime.Now),
            0, 0.00m, 0, 0,
            0.00m, 0.00m, 0.00m, 0.00m, 0.00m,
            0.00m, 0, 0, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveVehicleDailyStatistic_WhenIdExists() {
        VehicleDailyStatisticRepository repository = new();

        VehicleDailyStatistic testStat = new(
            0L, vehicleId, new DateOnly(2025, 1, 5),
            1, 10.00m, 30, 5,
            3.00m, 1.50m, 25.00m, 40.00m, 6.00m,
            1.20m, 0, 0, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testStat);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        VehicleDailyStatistic? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleDailyStatisticRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
