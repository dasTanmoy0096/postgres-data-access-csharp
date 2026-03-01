namespace DataTests.Services;

using System.Collections.Generic;

using Alert = Data.Models.Alert;
using AlertRepository = Data.Services.AlertRepository;
using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class AlertRepositoryTests {
    private readonly long driverId;
    private readonly long alertRuleId;
    private readonly long vehicleId;

    public AlertRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        alertRuleId = testDataFixture.GetAlertRuleId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnAlert_WhenIdExists() {
        AlertRepository repository = new();

        Alert testAlert = new(
            0L, alertRuleId, vehicleId, driverId, DateTime.Now,
            "critical", "Engine overheating", "Temperature exceeded 110C",
            34.05224000m, -118.24368000m, 22000.50m,
            true, "admin@fleet.com", DateTime.Now, "Engine serviced",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        Alert? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertId);
        Assert.Equal(alertRuleId, found.AlertRuleId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.AlertTimestamp);
        Assert.Equal("critical", found.SeverityLevel);
        Assert.Equal("Engine overheating", found.AlertMessage);
        Assert.Equal("Temperature exceeded 110C", found.AlertDetails);
        Assert.Equal(34.05224000m, found.Latitude);
        Assert.Equal(-118.24368000m, found.Longitude);
        Assert.Equal(22000.50m, found.OdometerKm);
        Assert.True(found.IsAcknowledged);
        Assert.Equal("admin@fleet.com", found.AcknowledgedBy);
        Assert.NotNull(found.AcknowledgedAt);
        Assert.Equal("Engine serviced", found.ResolutionNotes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        AlertRepository repository = new();
        Alert testAlert = new(
            0L, alertRuleId, vehicleId, null, DateTime.Now,
            "low", "Null test alert", null,
            null, null, null,
            false, null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        Alert? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertId);
        Assert.Equal(alertRuleId, found.AlertRuleId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.AlertTimestamp);
        Assert.Equal("low", found.SeverityLevel);
        Assert.Equal("Null test alert", found.AlertMessage);
        Assert.Null(found.AlertDetails);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.OdometerKm);
        Assert.False(found.IsAcknowledged);
        Assert.Null(found.AcknowledgedBy);
        Assert.Null(found.AcknowledgedAt);
        Assert.Null(found.ResolutionNotes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        AlertRepository repository = new();

        Alert? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        AlertRepository repository = new();

        Alert testAlert = new(
            0L, alertRuleId, vehicleId, driverId, DateTime.Now,
            "low", "Minor speed warning", "Vehicle slightly over limit",
            41.88420000m, -87.63280000m, 18500.00m,
            true, "admin@fleet.com", new DateTime(2025, 1, 15, 10, 30, 0), "Resolved by automated system",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        List<Alert> alerts = await repository.FindAllAsync();

        Assert.True(alerts.Count >= 1);

        bool found = false;
        foreach (Alert alert in alerts) {
            if (alert.AlertId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyAlert_WhenIdExists() {
        AlertRepository repository = new();

        DateTime alertTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Alert testAlert = new(
            0L, alertRuleId, vehicleId, driverId, alertTimestamp,
            "high", "Speed limit exceeded", "Vehicle exceeded speed limit on highway",
            40.71278000m, -74.00594000m, 15000.00m,
            false, "initial-admin@fleet.com", new DateTime(2025, 1, 10, 8, 0, 0), "Initial resolution notes",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        DateTime acknowledgedTime = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Alert updatedAlert = new(
            insertedId, alertRuleId, vehicleId, driverId, alertTimestamp,
            "high", "Speed limit exceeded", "Reviewed by dispatch",
            40.71278000m, -74.00594000m, 15000.00m,
            true, "dispatch@fleet.com", acknowledgedTime, "Driver warned",
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedAlert);
        Assert.True(updateResult);

        Alert? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertId);
        Assert.Equal(alertRuleId, found.AlertRuleId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(alertTimestamp, found.AlertTimestamp);
        Assert.Equal("high", found.SeverityLevel);
        Assert.Equal("Speed limit exceeded", found.AlertMessage);
        Assert.Equal("Reviewed by dispatch", found.AlertDetails);
        Assert.Equal(40.71278000m, found.Latitude);
        Assert.Equal(-74.00594000m, found.Longitude);
        Assert.Equal(15000.00m, found.OdometerKm);
        Assert.True(found.IsAcknowledged);
        Assert.Equal("dispatch@fleet.com", found.AcknowledgedBy);
        Assert.NotNull(found.AcknowledgedAt);
        Assert.Equal("Driver warned", found.ResolutionNotes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        AlertRepository repository = new();

        DateTime alertTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        Alert testAlert = new(
            0L, alertRuleId, vehicleId, driverId, alertTimestamp,
            "high", "Speed limit exceeded", "Vehicle exceeded speed limit on highway",
            40.71278000m, -74.00594000m, 15000.00m,
            true, "initial-admin@fleet.com", new DateTime(2025, 1, 10, 8, 0, 0), "Initial resolution notes",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        Alert updatedAlert = new(
            insertedId, alertRuleId, vehicleId, null, alertTimestamp,
            "low", "Null update alert", null,
            null, null, null,
            false, null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedAlert);
        Assert.True(updateResult);

        Alert? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertId);
        Assert.Equal(alertRuleId, found.AlertRuleId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.AlertTimestamp);
        Assert.Equal("low", found.SeverityLevel);
        Assert.Equal("Null update alert", found.AlertMessage);
        Assert.Null(found.AlertDetails);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.OdometerKm);
        Assert.False(found.IsAcknowledged);
        Assert.Null(found.AcknowledgedBy);
        Assert.Null(found.AcknowledgedAt);
        Assert.Null(found.ResolutionNotes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AlertRepository repository = new();
        Alert nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, long.MaxValue, DateTime.Now,
            "low", "Nonexistent alert", "Details for non-existent alert",
            37.77490000m, -122.41940000m, 5000.00m,
            true, "admin@fleet.com", new DateTime(2025, 1, 15, 10, 30, 0), "Resolved by automated system",
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveAlert_WhenIdExists() {
        AlertRepository repository = new();

        Alert testAlert = new(
            0L, alertRuleId, vehicleId, driverId, DateTime.Now,
            "low", "Minor alert", "Low priority alert details",
            42.36040000m, -71.05880000m, 12000.00m,
            true, "admin@fleet.com", new DateTime(2025, 1, 15, 10, 30, 0), "Resolved by automated system",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAlert);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Alert? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AlertRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
