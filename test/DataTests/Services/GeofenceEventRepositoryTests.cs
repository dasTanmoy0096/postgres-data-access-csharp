namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using GeofenceEvent = Data.Models.GeofenceEvent;
using GeofenceEventRepository = Data.Services.GeofenceEventRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class GeofenceEventRepositoryTests {
    private readonly long geofenceId;
    private readonly long vehicleId;

    public GeofenceEventRepositoryTests(TestDataFixture testDataFixture) {
        geofenceId = testDataFixture.GetGeofenceId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnGeofenceEvent_WhenIdExists() {
        GeofenceEventRepository repository = new();

        DateTime eventTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "exit", eventTimestamp,
            34.05300000m, -118.24400000m, 60.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        GeofenceEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceEventId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(geofenceId, found.GeofenceId);
        Assert.Equal("exit", found.EventType);
        Assert.Equal(34.05300000m, found.Latitude);
        Assert.Equal(-118.24400000m, found.Longitude);
        Assert.Equal(60.00m, found.SpeedKmh);
        Assert.Equal(eventTimestamp, found.EventTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        GeofenceEventRepository repository = new();

        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "enter", DateTime.Now,
            40.71300000m, -74.00600000m, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        GeofenceEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceEventId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(geofenceId, found.GeofenceId);
        Assert.Equal("enter", found.EventType);
        Assert.Equal(40.71300000m, found.Latitude);
        Assert.Equal(-74.00600000m, found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.NotEqual(DateTime.MinValue, found.EventTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        GeofenceEventRepository repository = new();

        GeofenceEvent? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        GeofenceEventRepository repository = new();

        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "enter", DateTime.Now,
            40.71278000m, -74.00594000m, 40.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        List<GeofenceEvent> events = await repository.FindAllAsync();

        Assert.True(events.Count >= 1);

        bool found = false;
        foreach (GeofenceEvent geoEvent in events) {
            if (geoEvent.GeofenceEventId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyGeofenceEvent_WhenIdExists() {
        GeofenceEventRepository repository = new();

        DateTime eventTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "enter", eventTimestamp,
            40.71300000m, -74.00600000m, 35.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        GeofenceEvent updatedEvent = new(
            insertedId, vehicleId, geofenceId, "exit", eventTimestamp,
            40.71500000m, -74.00800000m, 55.00m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEvent);
        Assert.True(updateResult);

        GeofenceEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceEventId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(geofenceId, found.GeofenceId);
        Assert.Equal("exit", found.EventType);
        Assert.Equal(40.71500000m, found.Latitude);
        Assert.Equal(-74.00800000m, found.Longitude);
        Assert.Equal(55.00m, found.SpeedKmh);
        Assert.Equal(eventTimestamp, found.EventTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        GeofenceEventRepository repository = new();

        DateTime eventTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "enter", eventTimestamp,
            40.71300000m, -74.00600000m, 35.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        GeofenceEvent updatedEvent = new(
            insertedId, vehicleId, geofenceId, "exit", eventTimestamp,
            40.71500000m, -74.00800000m, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEvent);
        Assert.True(updateResult);

        GeofenceEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceEventId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(geofenceId, found.GeofenceId);
        Assert.Equal("exit", found.EventType);
        Assert.Equal(40.71500000m, found.Latitude);
        Assert.Equal(-74.00800000m, found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.Equal(eventTimestamp, found.EventTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GeofenceEventRepository repository = new();
        GeofenceEvent nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, "enter", DateTime.Now,
            0.00m, 0.00m, 25.00m,
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveGeofenceEvent_WhenIdExists() {
        GeofenceEventRepository repository = new();

        GeofenceEvent testEvent = new(
            0L, vehicleId, geofenceId, "enter", DateTime.Now,
            40.71278000m, -74.00594000m, 45.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        GeofenceEvent? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GeofenceEventRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
