namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using FuelTelemetry = Data.Models.FuelTelemetry;
using FuelTelemetryRepository = Data.Services.FuelTelemetryRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class FuelTelemetryRepositoryTests {
    private readonly long vehicleId;

    public FuelTelemetryRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnFuelTelemetry_WhenIdExists() {
        FuelTelemetryRepository repository = new();

        DateTime telemetryTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        FuelTelemetry testFuel = new(
            0L, vehicleId, telemetryTimestamp,
            38.75m, 60.00m, 7.20m,
            14.00m, 13.50m, 420.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        FuelTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(telemetryTimestamp, found.TelemetryTimestamp);
        Assert.Equal(38.75m, found.FuelLevelLiters);
        Assert.Equal(60.00m, found.FuelLevelPercent);
        Assert.Equal(7.20m, found.FuelRateLitersPerHour);
        Assert.Equal(14.00m, found.InstantaneousFuelEconomyKmpl);
        Assert.Equal(13.50m, found.AverageFuelEconomyKmpl);
        Assert.Equal(420.00m, found.DistanceToEmptyKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        FuelTelemetryRepository repository = new();
        FuelTelemetry testFuel = new(
            0L, vehicleId, DateTime.Now,
            null, null, null,
            null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        FuelTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.NotEqual(DateTime.MinValue, found.TelemetryTimestamp);
        Assert.Null(found.FuelLevelLiters);
        Assert.Null(found.FuelLevelPercent);
        Assert.Null(found.FuelRateLitersPerHour);
        Assert.Null(found.InstantaneousFuelEconomyKmpl);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.DistanceToEmptyKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        FuelTelemetryRepository repository = new();

        FuelTelemetry? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        FuelTelemetryRepository repository = new();

        FuelTelemetry testFuel = new(
            0L, vehicleId, DateTime.Now,
            40.00m, 62.00m, 7.80m,
            13.00m, 12.50m, 380.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        List<FuelTelemetry> fuelRecords = await repository.FindAllAsync();

        Assert.True(fuelRecords.Count >= 1);

        bool found = false;
        foreach (FuelTelemetry fuel in fuelRecords) {
            if (fuel.FuelTelemetryId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyFuelTelemetry_WhenIdExists() {
        FuelTelemetryRepository repository = new();

        DateTime fuelTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        FuelTelemetry testFuel = new(
            0L, vehicleId, fuelTimestamp,
            42.50m, 65.00m, 8.50m,
            12.50m, 11.80m, 350.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        FuelTelemetry updatedFuel = new(
            insertedId, vehicleId, fuelTimestamp,
            35.00m, 54.00m, 9.00m,
            11.00m, 10.50m, 280.00m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedFuel);
        Assert.True(updateResult);

        FuelTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(fuelTimestamp, found.TelemetryTimestamp);
        Assert.Equal(35.00m, found.FuelLevelLiters);
        Assert.Equal(54.00m, found.FuelLevelPercent);
        Assert.Equal(9.00m, found.FuelRateLitersPerHour);
        Assert.Equal(11.00m, found.InstantaneousFuelEconomyKmpl);
        Assert.Equal(10.50m, found.AverageFuelEconomyKmpl);
        Assert.Equal(280.00m, found.DistanceToEmptyKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        FuelTelemetryRepository repository = new();

        DateTime fuelTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        FuelTelemetry testFuel = new(
            0L, vehicleId, fuelTimestamp,
            42.50m, 65.00m, 8.50m,
            12.50m, 11.80m, 350.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        FuelTelemetry updatedFuel = new(
            insertedId, vehicleId, fuelTimestamp,
            null, null, null,
            null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedFuel);
        Assert.True(updateResult);

        FuelTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(fuelTimestamp, found.TelemetryTimestamp);
        Assert.Null(found.FuelLevelLiters);
        Assert.Null(found.FuelLevelPercent);
        Assert.Null(found.FuelRateLitersPerHour);
        Assert.Null(found.InstantaneousFuelEconomyKmpl);
        Assert.Null(found.AverageFuelEconomyKmpl);
        Assert.Null(found.DistanceToEmptyKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FuelTelemetryRepository repository = new();
        FuelTelemetry nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.Now,
            30.00m, 46.00m, 6.50m,
            11.00m, 10.80m, 300.00m,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveFuelTelemetry_WhenIdExists() {
        FuelTelemetryRepository repository = new();

        FuelTelemetry testFuel = new(
            0L, vehicleId, DateTime.Now,
            45.00m, 70.00m, 9.00m,
            15.00m, 14.00m, 450.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFuel);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        FuelTelemetry? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FuelTelemetryRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
