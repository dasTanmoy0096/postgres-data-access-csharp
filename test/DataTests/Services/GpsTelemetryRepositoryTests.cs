namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using GpsTelemetry = Data.Models.GpsTelemetry;
using GpsTelemetryRepository = Data.Services.GpsTelemetryRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class GpsTelemetryRepositoryTests {
    private readonly long vehicleId;

    public GpsTelemetryRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnGpsTelemetry_WhenIdExists() {
        GpsTelemetryRepository repository = new();

        DateTime gpsTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GpsTelemetry testGps = new(
            0L, vehicleId, gpsTimestamp,
            34.05224000m, -118.24368000m, 71.00m,
            88.50m, 270.00m, 2.00m, 15, 25000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        GpsTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GpsTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(gpsTimestamp, found.GpsTimestamp);
        Assert.Equal(34.05224000m, found.Latitude);
        Assert.Equal(-118.24368000m, found.Longitude);
        Assert.Equal(71.00m, found.AltitudeMeters);
        Assert.Equal(88.50m, found.SpeedKmh);
        Assert.Equal(270.00m, found.HeadingDegrees);
        Assert.Equal(2.00m, found.GpsAccuracyMeters);
        Assert.Equal(15, found.SatelliteCount);
        Assert.Equal(25000.00m, found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        GpsTelemetryRepository repository = new();
        GpsTelemetry testGps = new(
            0L, vehicleId, DateTime.Now,
            48.85661000m, 2.35222000m, null,
            null, null, null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        GpsTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GpsTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.NotEqual(DateTime.MinValue, found.GpsTimestamp);
        Assert.Equal(48.85661000m, found.Latitude);
        Assert.Equal(2.35222000m, found.Longitude);
        Assert.Null(found.AltitudeMeters);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.HeadingDegrees);
        Assert.Null(found.GpsAccuracyMeters);
        Assert.Null(found.SatelliteCount);
        Assert.Null(found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        GpsTelemetryRepository repository = new();

        GpsTelemetry? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        GpsTelemetryRepository repository = new();

        GpsTelemetry testGps = new(
            0L, vehicleId, DateTime.Now,
            51.50735000m, -0.12776000m, 25.00m,
            45.00m, 90.00m, 4.00m, 10, 12000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        List<GpsTelemetry> gpsRecords = await repository.FindAllAsync();

        Assert.True(gpsRecords.Count >= 1);

        bool found = false;
        foreach (GpsTelemetry gpsTelemetry in gpsRecords) {
            if (gpsTelemetry.GpsTelemetryId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyGpsTelemetry_WhenIdExists() {
        GpsTelemetryRepository repository = new();

        DateTime gpsTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GpsTelemetry testGps = new(
            0L, vehicleId, gpsTimestamp,
            40.71278000m, -74.00594000m, 10.00m,
            55.00m, 180.00m, 3.50m, 12, 15000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        GpsTelemetry updatedGps = new(
            insertedId, vehicleId, gpsTimestamp,
            40.71300000m, -74.00600000m, 15.00m,
            65.00m, 190.00m, 2.50m, 14, 15005.00m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedGps);
        Assert.True(updateResult);

        GpsTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GpsTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(gpsTimestamp, found.GpsTimestamp);
        Assert.Equal(40.71300000m, found.Latitude);
        Assert.Equal(-74.00600000m, found.Longitude);
        Assert.Equal(15.00m, found.AltitudeMeters);
        Assert.Equal(65.00m, found.SpeedKmh);
        Assert.Equal(190.00m, found.HeadingDegrees);
        Assert.Equal(2.50m, found.GpsAccuracyMeters);
        Assert.Equal(14, found.SatelliteCount);
        Assert.Equal(15005.00m, found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        GpsTelemetryRepository repository = new();

        DateTime gpsTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GpsTelemetry testGps = new(
            0L, vehicleId, gpsTimestamp,
            40.71278000m, -74.00594000m, 10.00m,
            55.00m, 180.00m, 3.50m, 12, 15000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        GpsTelemetry updatedGps = new(
            insertedId, vehicleId, gpsTimestamp,
            51.50735000m, -0.12776000m, null,
            null, null, null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedGps);
        Assert.True(updateResult);

        GpsTelemetry? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GpsTelemetryId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(gpsTimestamp, found.GpsTimestamp);
        Assert.Equal(51.50735000m, found.Latitude);
        Assert.Equal(-0.12776000m, found.Longitude);
        Assert.Null(found.AltitudeMeters);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.HeadingDegrees);
        Assert.Null(found.GpsAccuracyMeters);
        Assert.Null(found.SatelliteCount);
        Assert.Null(found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GpsTelemetryRepository repository = new();
        GpsTelemetry nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.Now,
            0.00000000m, 0.00000000m, 5.00m,
            30.00m, 45.00m, 5.00m, 8, 5000.00m,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveGpsTelemetry_WhenIdExists() {
        GpsTelemetryRepository repository = new();

        GpsTelemetry testGps = new(
            0L, vehicleId, DateTime.Now,
            51.50735000m, -0.12776000m, 30.00m,
            50.00m, 120.00m, 3.00m, 11, 18000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGps);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        GpsTelemetry? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GpsTelemetryRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
