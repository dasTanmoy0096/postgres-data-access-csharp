namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DriverBehaviorEvent = Data.Models.DriverBehaviorEvent;
using DriverBehaviorEventRepository = Data.Services.DriverBehaviorEventRepository;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class DriverBehaviorEventRepositoryTests {
    private readonly long driverId;
    private readonly long tripId;

    public DriverBehaviorEventRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        tripId = testDataFixture.GetTripId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnDriverBehaviorEvent_WhenIdExists() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "rapid_acceleration", "high",
            34.05223400m, -118.24368500m, 80.00m, 1.200m,
            5, "Exceeded threshold", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        DriverBehaviorEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BehaviorEventId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(driverId, found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.EventTimestamp);
        Assert.Equal("rapid_acceleration", found.EventType);
        Assert.Equal("high", found.SeverityLevel);
        Assert.Equal(34.05223400m, found.Latitude);
        Assert.Equal(-118.24368500m, found.Longitude);
        Assert.Equal(80.00m, found.SpeedKmh);
        Assert.Equal(1.200m, found.AccelerationG);
        Assert.Equal(5, found.EventDurationSeconds);
        Assert.Equal("Exceeded threshold", found.EventDetails);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "hard_braking", "medium",
            null, null, null, null,
            null, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        DriverBehaviorEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BehaviorEventId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(driverId, found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.EventTimestamp);
        Assert.Equal("hard_braking", found.EventType);
        Assert.Equal("medium", found.SeverityLevel);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.AccelerationG);
        Assert.Null(found.EventDurationSeconds);
        Assert.Null(found.EventDetails);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "speeding", "low",
            42.36040000m, -71.05880000m, 75.00m, 0.300m,
            2, "Minor speeding", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        List<DriverBehaviorEvent> events = await repository.FindAllAsync();

        Assert.True(events.Count >= 1);

        bool found = false;
        foreach (DriverBehaviorEvent evt in events) {
            if (evt.BehaviorEventId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyDriverBehaviorEvent_WhenIdExists() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "hard_braking", "low",
            40.71427800m, -74.00597200m, 55.00m, 0.500m,
            2, "Initial observation", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        DriverBehaviorEvent updatedEvent = new(
            insertedId, tripId, driverId, DateTime.Now, "hard_braking", "critical",
            40.71500000m, -74.00600000m, 90.00m, 1.500m,
            8, "Emergency braking event", DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEvent);
        Assert.True(updateResult);

        DriverBehaviorEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BehaviorEventId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(driverId, found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.EventTimestamp);
        Assert.Equal("hard_braking", found.EventType);
        Assert.Equal("critical", found.SeverityLevel);
        Assert.Equal(40.71500000m, found.Latitude);
        Assert.Equal(-74.00600000m, found.Longitude);
        Assert.Equal(90.00m, found.SpeedKmh);
        Assert.Equal(1.500m, found.AccelerationG);
        Assert.Equal(8, found.EventDurationSeconds);
        Assert.Equal("Emergency braking event", found.EventDetails);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "hard_braking", "low",
            40.71427800m, -74.00597200m, 55.00m, 0.500m,
            2, "Initial observation", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        DriverBehaviorEvent updatedEvent = new(
            insertedId, tripId, driverId, DateTime.Now, "rapid_acceleration", "high",
            null, null, null, null,
            null, null, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedEvent);
        Assert.True(updateResult);

        DriverBehaviorEvent? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.BehaviorEventId);
        Assert.Equal(tripId, found.TripId);
        Assert.Equal(driverId, found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.EventTimestamp);
        Assert.Equal("rapid_acceleration", found.EventType);
        Assert.Equal("high", found.SeverityLevel);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.SpeedKmh);
        Assert.Null(found.AccelerationG);
        Assert.Null(found.EventDurationSeconds);
        Assert.Null(found.EventDetails);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverBehaviorEventRepository repository = new();
        DriverBehaviorEvent nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, DateTime.MinValue,
            "speeding", "low", 40.71278000m, -74.00594000m, 60.00m, 0.200m,
            1, "Test event", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveDriverBehaviorEvent_WhenIdExists() {
        DriverBehaviorEventRepository repository = new();

        DriverBehaviorEvent testEvent = new(
            0L, tripId, driverId, DateTime.Now, "swerving", "medium",
            33.44840000m, -112.07400000m, 45.00m, 0.600m,
            4, "Lane departure", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testEvent);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        DriverBehaviorEvent? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverBehaviorEventRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
