namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using TripWaypoint = Data.Models.TripWaypoint;
using TripWaypointRepository = Data.Services.TripWaypointRepository;

public sealed class TripWaypointRepositoryTests {
    private readonly long tripId;

    public TripWaypointRepositoryTests(TestDataFixture testDataFixture) {
        tripId = testDataFixture.GetTripId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnTripWaypoint_WhenIdExists() {
        TripWaypointRepository repository = new();

        DateTime waypointTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        TripWaypoint testWaypoint = new(
            0L, tripId, waypointTimestamp, 2,
            34.05223400m, -118.24368500m, 72.30m, 270.00m, 25000.75m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        TripWaypoint? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.WaypointId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(2, found.WaypointSequence);
        Assert.Equal(34.05223400m, found.Latitude);
        Assert.Equal(-118.24368500m, found.Longitude);
        Assert.Equal(72.30m, found.SpeedKmh);
        Assert.Equal(270.00m, found.HeadingDegrees);
        Assert.Equal(25000.75m, found.OdometerKm);
        Assert.Equal(waypointTimestamp, found.WaypointTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        TripWaypointRepository repository = new();
        TripWaypoint testWaypoint = new(
            0L, tripId, DateTime.Now, 10,
            48.85661000m, 2.35222000m, null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        TripWaypoint? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.WaypointId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(10, found.WaypointSequence);
        Assert.Equal(48.85661000m, found.Latitude);
        Assert.Equal(2.35222000m, found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.HeadingDegrees);
        Assert.Null(found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.WaypointTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        TripWaypointRepository repository = new();

        TripWaypoint? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        TripWaypointRepository repository = new();

        TripWaypoint testWaypoint = new(
            0L, tripId, DateTime.Now, 3,
            40.71427800m, -74.00597200m, 60.00m, 200.00m, 16000.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        List<TripWaypoint> waypoints = await repository.FindAllAsync();

        Assert.True(waypoints.Count >= 1);

        bool found = false;
        foreach (TripWaypoint tripWaypoint in waypoints) {
            if (tripWaypoint.WaypointId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyTripWaypoint_WhenIdExists() {
        TripWaypointRepository repository = new();

        TripWaypoint testWaypoint = new(
            0L, tripId, DateTime.Now, 4,
            40.71427800m, -74.00597200m, 55.50m, 180.25m, 15000.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        DateTime updatedTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        TripWaypoint updatedWaypoint = new(
            insertedId, tripId, updatedTimestamp, 5,
            34.05223400m, -118.24368500m, 72.30m, 270.00m, 15100.75m,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedWaypoint);
        Assert.True(updateResult);

        TripWaypoint? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.WaypointId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(5, found.WaypointSequence);
        Assert.Equal(34.05223400m, found.Latitude);
        Assert.Equal(-118.24368500m, found.Longitude);
        Assert.Equal(72.30m, found.SpeedKmh);
        Assert.Equal(270.00m, found.HeadingDegrees);
        Assert.Equal(15100.75m, found.OdometerKm);
        Assert.Equal(updatedTimestamp, found.WaypointTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        TripWaypointRepository repository = new();

        TripWaypoint testWaypoint = new(
            0L, tripId, DateTime.Now, 4,
            40.71427800m, -74.00597200m, 55.50m, 180.25m, 15000.50m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        TripWaypoint updatedWaypoint = new(
            insertedId, tripId, DateTime.Now, 7,
            34.05223400m, -118.24368500m, null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedWaypoint);
        Assert.True(updateResult);

        TripWaypoint? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.WaypointId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(7, found.WaypointSequence);
        Assert.Equal(34.05223400m, found.Latitude);
        Assert.Equal(-118.24368500m, found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.HeadingDegrees);
        Assert.Null(found.OdometerKm);
        Assert.NotEqual(DateTime.MinValue, found.WaypointTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TripWaypointRepository repository = new();
        TripWaypoint nonExistent = new(
            long.MaxValue, long.MaxValue, DateTime.MinValue, 0,
            0.00m, 0.00m, 35.00m, 90.00m, 1000.00m, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveTripWaypoint_WhenIdExists() {
        TripWaypointRepository repository = new();

        TripWaypoint testWaypoint = new(
            0L, tripId, DateTime.Now, 6,
            40.71427800m, -74.00597200m, 48.00m, 150.00m, 17500.00m,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testWaypoint);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        TripWaypoint? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TripWaypointRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
