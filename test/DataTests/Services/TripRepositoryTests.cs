namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using Trip = Data.Models.Trip;
using TripRepository = Data.Services.TripRepository;

public sealed class TripRepositoryTests {
    private readonly long driverId;
    private readonly long vehicleId;

    public TripRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnTrip_WhenIdExists() {
        TripRepository repository = new();

        DateTime tripStartTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DateTime tripEndTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Trip testTrip = new(
            0L, vehicleId, driverId, tripStartTimestamp, tripEndTimestamp,
            34.05224000m, -118.24368000m, 34.06220000m, -118.23010000m,
            25000.00m, 25032.80m, 32.80m, 45, 55.50m, 90.00m,
            5, 8.50m, 15.30m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        Trip? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TripId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(tripStartTimestamp, found.TripStartTimestamp);
        Assert.Equal(tripEndTimestamp, found.TripEndTimestamp);
        Assert.Equal(34.05224000m, found.StartLatitude);
        Assert.Equal(-118.24368000m, found.StartLongitude);
        Assert.Equal(34.06220000m, found.EndLatitude);
        Assert.Equal(-118.23010000m, found.EndLongitude);
        Assert.Equal(25000.00m, found.StartOdometerKm);
        Assert.Equal(25032.80m, found.EndOdometerKm);
        Assert.Equal(32.80m, found.TotalDistanceKm);
        Assert.Equal(45, found.TotalDurationMinutes);
        Assert.Equal(55.50m, found.AverageSpeedKmh);
        Assert.Equal(90.00m, found.MaxSpeedKmh);
        Assert.Equal(5, found.IdleTimeMinutes);
        Assert.Equal(8.50m, found.FuelConsumedLiters);
        Assert.Equal(15.30m, found.EnergyConsumedKwh);
        Assert.Equal("commute", found.TripPurpose);
        Assert.Equal("in_progress", found.TripStatus);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        TripRepository repository = new();
        Trip testTrip = new(
            0L, vehicleId, null, DateTime.Now, null,
            null, null, null, null,
            null, null, null, null, null, null,
            null, null, null, null, "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        Trip? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TripId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.Null(found.TripEndTimestamp);
        Assert.Null(found.StartLatitude);
        Assert.Null(found.StartLongitude);
        Assert.Null(found.EndLatitude);
        Assert.Null(found.EndLongitude);
        Assert.Null(found.StartOdometerKm);
        Assert.Null(found.EndOdometerKm);
        Assert.Null(found.TotalDistanceKm);
        Assert.Null(found.TotalDurationMinutes);
        Assert.Null(found.AverageSpeedKmh);
        Assert.Null(found.MaxSpeedKmh);
        Assert.Null(found.IdleTimeMinutes);
        Assert.Null(found.FuelConsumedLiters);
        Assert.Null(found.EnergyConsumedKwh);
        Assert.Null(found.TripPurpose);
        Assert.Equal("in_progress", found.TripStatus);
        Assert.NotEqual(DateTime.MinValue, found.TripStartTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        TripRepository repository = new();

        Trip? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        TripRepository repository = new();

        Trip testTrip = new(
            0L, vehicleId, driverId, DateTime.Now, DateTime.Now,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 55.50m, 90.00m,
            8, 4.20m, 12.50m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        List<Trip> trips = await repository.FindAllAsync();

        Assert.True(trips.Count >= 1);

        bool found = false;
        foreach (Trip trip in trips) {
            if (trip.TripId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyTrip_WhenIdExists() {
        TripRepository repository = new();

        DateTime tripStart = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Trip testTrip = new(
            0L, vehicleId, driverId, tripStart, tripStart,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 55.50m, 90.00m,
            8, 4.20m, 12.50m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        DateTime tripEnd = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Trip updatedTrip = new(
            insertedId, vehicleId, driverId, tripStart, tripEnd,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 45.50m, 80.00m,
            8, 5.20m, 10.80m, "commute", "completed",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedTrip);
        Assert.True(updateResult);

        Trip? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TripId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(tripStart, found.TripStartTimestamp);
        Assert.Equal(tripEnd, found.TripEndTimestamp);
        Assert.Equal(40.71278000m, found.StartLatitude);
        Assert.Equal(-74.00594000m, found.StartLongitude);
        Assert.Equal(40.75890000m, found.EndLatitude);
        Assert.Equal(-73.98513000m, found.EndLongitude);
        Assert.Equal(15000.00m, found.StartOdometerKm);
        Assert.Equal(15045.50m, found.EndOdometerKm);
        Assert.Equal(45.50m, found.TotalDistanceKm);
        Assert.Equal(60, found.TotalDurationMinutes);
        Assert.Equal(45.50m, found.AverageSpeedKmh);
        Assert.Equal(80.00m, found.MaxSpeedKmh);
        Assert.Equal(8, found.IdleTimeMinutes);
        Assert.Equal(5.20m, found.FuelConsumedLiters);
        Assert.Equal(10.80m, found.EnergyConsumedKwh);
        Assert.Equal("commute", found.TripPurpose);
        Assert.Equal("completed", found.TripStatus);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        TripRepository repository = new();

        DateTime tripStart = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Trip testTrip = new(
            0L, vehicleId, driverId, tripStart, tripStart,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 55.50m, 90.00m,
            8, 4.20m, 12.50m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        Trip updatedTrip = new(
            insertedId, vehicleId, null, tripStart, null,
            null, null, null, null,
            null, null, null, null, null, null,
            null, null, null, null, "cancelled",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedTrip);
        Assert.True(updateResult);

        Trip? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.TripId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.Null(found.TripEndTimestamp);
        Assert.Null(found.StartLatitude);
        Assert.Null(found.StartLongitude);
        Assert.Null(found.EndLatitude);
        Assert.Null(found.EndLongitude);
        Assert.Null(found.StartOdometerKm);
        Assert.Null(found.EndOdometerKm);
        Assert.Null(found.TotalDistanceKm);
        Assert.Null(found.TotalDurationMinutes);
        Assert.Null(found.AverageSpeedKmh);
        Assert.Null(found.MaxSpeedKmh);
        Assert.Null(found.IdleTimeMinutes);
        Assert.Null(found.FuelConsumedLiters);
        Assert.Null(found.EnergyConsumedKwh);
        Assert.Null(found.TripPurpose);
        Assert.Equal("cancelled", found.TripStatus);
        Assert.Equal(tripStart, found.TripStartTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TripRepository repository = new();
        Trip nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, DateTime.Now, DateTime.Now,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 55.50m, 90.00m,
            8, 4.20m, 12.50m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveTrip_WhenIdExists() {
        TripRepository repository = new();

        Trip testTrip = new(
            0L, vehicleId, driverId, DateTime.Now, DateTime.Now,
            40.71278000m, -74.00594000m, 40.75890000m, -73.98513000m,
            15000.00m, 15045.50m, 45.50m, 60, 55.50m, 90.00m,
            8, 4.20m, 12.50m, "commute", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTrip);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Trip? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        TripRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
