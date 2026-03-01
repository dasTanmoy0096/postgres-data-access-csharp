namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TelemetryReading = Data.Models.TelemetryReading;
using TelemetryReadingRepository = Data.Services.TelemetryReadingRepository;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class TelemetryReadingRepositoryTests {
    private readonly long vehicleSensorId;

    public TelemetryReadingRepositoryTests(TestDataFixture testDataFixture) {
        vehicleSensorId = testDataFixture.GetVehicleSensorId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnTelemetryReading_WhenIdExists() {
        TelemetryReadingRepository repository = new();

        DateTime readingTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        TelemetryReading testReading = new(
            0L, vehicleSensorId, readingTimestamp, 98.765432m,
            0.88m, false, "Sensor calibration issue", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        TelemetryReading? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TelemetryReadingId);
        Assert.Equal(vehicleSensorId, found.VehicleSensorId);
        Assert.Equal(readingTimestamp, found.ReadingTimestamp);
        Assert.Equal(98.765432m, found.ReadingValue);
        Assert.Equal(0.88m, found.ReadingQualityScore);
        Assert.False(found.IsAnomaly);
        Assert.Equal("Sensor calibration issue", found.AnomalyReason);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        TelemetryReadingRepository repository = new();

        TelemetryReading testReading = new(
            0L, vehicleSensorId, DateTime.Now, 42.000000m,
            null, false, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        TelemetryReading? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TelemetryReadingId);
        Assert.Equal(vehicleSensorId, found.VehicleSensorId);
        Assert.NotEqual(DateTime.MinValue, found.ReadingTimestamp);
        Assert.Equal(42.000000m, found.ReadingValue);
        Assert.Null(found.ReadingQualityScore);
        Assert.False(found.IsAnomaly);
        Assert.Null(found.AnomalyReason);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        TelemetryReadingRepository repository = new();

        TelemetryReading? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        TelemetryReadingRepository repository = new();

        TelemetryReading testReading = new(
            0L, vehicleSensorId, DateTime.Now, 55.000000m,
            0.92m, true, "Sudden spike detected", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        List<TelemetryReading> readings = await repository.FindAllAsync();

        Assert.True(readings.Count >= 1);

        bool found = false;
        foreach (TelemetryReading telemetryReading in readings) {
            if (telemetryReading.TelemetryReadingId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyTelemetryReading_WhenIdExists() {
        TelemetryReadingRepository repository = new();

        TelemetryReading testReading = new(
            0L, vehicleSensorId, DateTime.Now, 42.123456m,
            0.95m, false, "Baseline reading", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        DateTime readingTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        TelemetryReading updatedReading = new(
            insertedId, vehicleSensorId, readingTimestamp, 99.654321m,
            0.75m, true, "Spike detected", DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedReading);
        Assert.True(updateResult);

        TelemetryReading? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TelemetryReadingId);
        Assert.Equal(vehicleSensorId, found.VehicleSensorId);
        Assert.Equal(readingTimestamp, found.ReadingTimestamp);
        Assert.Equal(99.654321m, found.ReadingValue);
        Assert.Equal(0.75m, found.ReadingQualityScore);
        Assert.True(found.IsAnomaly);
        Assert.Equal("Spike detected", found.AnomalyReason);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        TelemetryReadingRepository repository = new();

        TelemetryReading testReading = new(
            0L, vehicleSensorId, DateTime.Now, 42.123456m,
            0.95m, false, "Baseline reading", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        TelemetryReading updatedReading = new(
            insertedId, vehicleSensorId, DateTime.Now, 77.888888m,
            null, true, null, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedReading);
        Assert.True(updateResult);

        TelemetryReading? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TelemetryReadingId);
        Assert.Equal(vehicleSensorId, found.VehicleSensorId);
        Assert.NotEqual(DateTime.MinValue, found.ReadingTimestamp);
        Assert.Equal(77.888888m, found.ReadingValue);
        Assert.Null(found.ReadingQualityScore);
        Assert.True(found.IsAnomaly);
        Assert.Null(found.AnomalyReason);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TelemetryReadingRepository repository = new();
        TelemetryReading nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.MinValue, 0.00m,
            0.85m, true, "Calibration drift", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveTelemetryReading_WhenIdExists() {
        TelemetryReadingRepository repository = new();

        TelemetryReading testReading = new(
            0L, vehicleSensorId, DateTime.Now, 10.000000m,
            0.90m, true, "Sensor malfunction", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testReading);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        TelemetryReading? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TelemetryReadingRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
