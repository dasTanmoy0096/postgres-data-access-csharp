namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using BatteryTelemetry = Data.Models.BatteryTelemetry;
using BatteryTelemetryRepository = Data.Services.BatteryTelemetryRepository;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class BatteryTelemetryRepositoryTests {
    private readonly long vehicleId;

    public BatteryTelemetryRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnBatteryTelemetry_WhenIdExists() {
        BatteryTelemetryRepository repository = new();

        DateTime telemetryTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        BatteryTelemetry testBattery = new(
            0L, vehicleId, telemetryTimestamp,
            72.00m, 390.50m, 12.00m,
            22.00m, 92.50m, 280.00m,
            "discharging", 0,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        BatteryTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BatteryTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(telemetryTimestamp, found.TelemetryTimestamp);
        Assert.Equal(72.00m, found.BatteryChargePercent);
        Assert.Equal(390.50m, found.BatteryVoltageVolts);
        Assert.Equal(12.00m, found.BatteryCurrentAmps);
        Assert.Equal(22.00m, found.BatteryTemperatureCelsius);
        Assert.Equal(92.50m, found.BatteryHealthPercent);
        Assert.Equal(280.00m, found.RangeRemainingKm);
        Assert.Equal("discharging", found.ChargingStatus);
        Assert.Equal(0, found.EstimatedTimeToFullChargeMinutes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        BatteryTelemetryRepository repository = new();
        BatteryTelemetry testBattery = new(
            0L, vehicleId, DateTime.Now,
            null, null, null,
            null, null, null,
            null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        BatteryTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BatteryTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.NotEqual(DateTime.MinValue, found.TelemetryTimestamp);
        Assert.Null(found.BatteryChargePercent);
        Assert.Null(found.BatteryVoltageVolts);
        Assert.Null(found.BatteryCurrentAmps);
        Assert.Null(found.BatteryTemperatureCelsius);
        Assert.Null(found.BatteryHealthPercent);
        Assert.Null(found.RangeRemainingKm);
        Assert.Null(found.ChargingStatus);
        Assert.Null(found.EstimatedTimeToFullChargeMinutes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        BatteryTelemetryRepository repository = new();

        BatteryTelemetry? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        BatteryTelemetryRepository repository = new();

        BatteryTelemetry testBattery = new(
            0L, vehicleId, DateTime.Now,
            60.00m, 380.00m, 10.00m,
            23.00m, 90.00m, 250.00m,
            "idle", 0,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        List<BatteryTelemetry> batteryRecords = await repository.FindAllAsync();

        Assert.True(batteryRecords.Count >= 1);

        bool found = false;
        foreach (BatteryTelemetry battery in batteryRecords) {
            if (battery.BatteryTelemetryId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyBatteryTelemetry_WhenIdExists() {
        BatteryTelemetryRepository repository = new();

        DateTime batteryTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        BatteryTelemetry testBattery = new(
            0L, vehicleId, batteryTimestamp,
            85.50m, 400.00m, 15.00m,
            25.00m, 95.00m, 320.00m,
            "charging", 45,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        BatteryTelemetry updatedBattery = new(
            insertedId, vehicleId, batteryTimestamp,
            100.00m, 410.00m, 0.50m,
            24.00m, 95.00m, 400.00m,
            "full", 0,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedBattery);
        Assert.True(updateResult);

        BatteryTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BatteryTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(batteryTimestamp, found.TelemetryTimestamp);
        Assert.Equal(100.00m, found.BatteryChargePercent);
        Assert.Equal(410.00m, found.BatteryVoltageVolts);
        Assert.Equal(0.50m, found.BatteryCurrentAmps);
        Assert.Equal(24.00m, found.BatteryTemperatureCelsius);
        Assert.Equal(95.00m, found.BatteryHealthPercent);
        Assert.Equal(400.00m, found.RangeRemainingKm);
        Assert.Equal("full", found.ChargingStatus);
        Assert.Equal(0, found.EstimatedTimeToFullChargeMinutes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        BatteryTelemetryRepository repository = new();

        DateTime batteryTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        BatteryTelemetry testBattery = new(
            0L, vehicleId, batteryTimestamp,
            85.50m, 400.00m, 15.00m,
            25.00m, 95.00m, 320.00m,
            "charging", 45,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        DateTime updatedTimestamp = new(2026, 3, 1, 12, 0, 0);
        BatteryTelemetry updatedBattery = new(
            insertedId, vehicleId, updatedTimestamp,
            null, null, null,
            null, null, null,
            null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedBattery);
        Assert.True(updateResult);

        BatteryTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BatteryTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(updatedTimestamp, found.TelemetryTimestamp);
        Assert.Null(found.BatteryChargePercent);
        Assert.Null(found.BatteryVoltageVolts);
        Assert.Null(found.BatteryCurrentAmps);
        Assert.Null(found.BatteryTemperatureCelsius);
        Assert.Null(found.BatteryHealthPercent);
        Assert.Null(found.RangeRemainingKm);
        Assert.Null(found.ChargingStatus);
        Assert.Null(found.EstimatedTimeToFullChargeMinutes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        BatteryTelemetryRepository repository = new();
        BatteryTelemetry nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.Now,
            50.00m, 370.00m, 8.00m,
            20.00m, 88.00m, 200.00m,
            "discharging", 0,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveBatteryTelemetry_WhenIdExists() {
        BatteryTelemetryRepository repository = new();

        BatteryTelemetry testBattery = new(
            0L, vehicleId, DateTime.Now,
            55.00m, 375.00m, 9.00m,
            21.00m, 89.00m, 230.00m,
            "charging", 30,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testBattery);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        BatteryTelemetry? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        BatteryTelemetryRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
