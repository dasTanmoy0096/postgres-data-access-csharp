namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using EngineTelemetry = Data.Models.EngineTelemetry;
using EngineTelemetryRepository = Data.Services.EngineTelemetryRepository;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class EngineTelemetryRepositoryTests {
    private readonly long vehicleId;

    public EngineTelemetryRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnEngineTelemetry_WhenIdExists() {
        EngineTelemetryRepository repository = new();

        DateTime telemetryTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        EngineTelemetry testEngine = new(
            0L, vehicleId, telemetryTimestamp,
            2800, 65.00m, 88.50m,
            340.00m, 105.00m, 30.00m,
            40.00m, 290.00m, 980.25m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        EngineTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.EngineTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(telemetryTimestamp, found.TelemetryTimestamp);
        Assert.Equal(2800, found.EngineRpm);
        Assert.Equal(65.00m, found.EngineLoadPercent);
        Assert.Equal(88.50m, found.CoolantTemperatureCelsius);
        Assert.Equal(340.00m, found.OilPressureKpa);
        Assert.Equal(105.00m, found.OilTemperatureCelsius);
        Assert.Equal(30.00m, found.IntakeAirTemperatureCelsius);
        Assert.Equal(40.00m, found.ThrottlePositionPercent);
        Assert.Equal(290.00m, found.FuelPressureKpa);
        Assert.Equal(980.25m, found.EngineRuntimeHours);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        EngineTelemetryRepository repository = new();
        EngineTelemetry testEngine = new(
            0L, vehicleId, DateTime.Now,
            null, null, null,
            null, null, null,
            null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        EngineTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.EngineTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.NotEqual(DateTime.MinValue, found.TelemetryTimestamp);
        Assert.Null(found.EngineRpm);
        Assert.Null(found.EngineLoadPercent);
        Assert.Null(found.CoolantTemperatureCelsius);
        Assert.Null(found.OilPressureKpa);
        Assert.Null(found.OilTemperatureCelsius);
        Assert.Null(found.IntakeAirTemperatureCelsius);
        Assert.Null(found.ThrottlePositionPercent);
        Assert.Null(found.FuelPressureKpa);
        Assert.Null(found.EngineRuntimeHours);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        EngineTelemetryRepository repository = new();

        EngineTelemetry? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        EngineTelemetryRepository repository = new();

        EngineTelemetry testEngine = new(
            0L, vehicleId, DateTime.Now,
            2200, 55.00m, 85.00m,
            330.00m, 100.00m, 28.00m,
            35.00m, 280.00m, 800.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        List<EngineTelemetry> engineRecords = await repository.FindAllAsync();

        Assert.True(engineRecords.Count >= 1);

        bool found = false;
        foreach (EngineTelemetry engine in engineRecords) {
            if (engine.EngineTelemetryId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyEngineTelemetry_WhenIdExists() {
        EngineTelemetryRepository repository = new();

        DateTime engineTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        EngineTelemetry testEngine = new(
            0L, vehicleId, engineTimestamp,
            3500, 75.50m, 90.00m,
            350.00m, 110.00m, 35.00m,
            45.00m, 300.00m, 1250.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        EngineTelemetry updatedEngine = new(
            insertedId, vehicleId, engineTimestamp,
            4000, 80.00m, 95.00m,
            360.00m, 115.00m, 38.00m,
            50.00m, 310.00m, 1260.75m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEngine);
        Assert.True(updateResult);

        EngineTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.EngineTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(engineTimestamp, found.TelemetryTimestamp);
        Assert.Equal(4000, found.EngineRpm);
        Assert.Equal(80.00m, found.EngineLoadPercent);
        Assert.Equal(95.00m, found.CoolantTemperatureCelsius);
        Assert.Equal(360.00m, found.OilPressureKpa);
        Assert.Equal(115.00m, found.OilTemperatureCelsius);
        Assert.Equal(38.00m, found.IntakeAirTemperatureCelsius);
        Assert.Equal(50.00m, found.ThrottlePositionPercent);
        Assert.Equal(310.00m, found.FuelPressureKpa);
        Assert.Equal(1260.75m, found.EngineRuntimeHours);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        EngineTelemetryRepository repository = new();

        DateTime engineTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        EngineTelemetry testEngine = new(
            0L, vehicleId, engineTimestamp,
            3500, 75.50m, 90.00m,
            350.00m, 110.00m, 35.00m,
            45.00m, 300.00m, 1250.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        EngineTelemetry updatedEngine = new(
            insertedId, vehicleId, engineTimestamp,
            null, null, null,
            null, null, null,
            null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEngine);
        Assert.True(updateResult);

        EngineTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.EngineTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(engineTimestamp, found.TelemetryTimestamp);
        Assert.Null(found.EngineRpm);
        Assert.Null(found.EngineLoadPercent);
        Assert.Null(found.CoolantTemperatureCelsius);
        Assert.Null(found.OilPressureKpa);
        Assert.Null(found.OilTemperatureCelsius);
        Assert.Null(found.IntakeAirTemperatureCelsius);
        Assert.Null(found.ThrottlePositionPercent);
        Assert.Null(found.FuelPressureKpa);
        Assert.Null(found.EngineRuntimeHours);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        EngineTelemetryRepository repository = new();
        EngineTelemetry nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.Now,
            1800, 45.00m, 80.00m,
            320.00m, 95.00m, 25.00m,
            30.00m, 270.00m, 600.00m,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveEngineTelemetry_WhenIdExists() {
        EngineTelemetryRepository repository = new();

        EngineTelemetry testEngine = new(
            0L, vehicleId, DateTime.Now,
            3000, 60.00m, 87.00m,
            345.00m, 102.00m, 32.00m,
            40.00m, 295.00m, 950.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEngine);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        EngineTelemetry? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        EngineTelemetryRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
