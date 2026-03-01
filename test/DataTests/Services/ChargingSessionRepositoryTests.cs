namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using ChargingSession = Data.Models.ChargingSession;
using ChargingSessionRepository = Data.Services.ChargingSessionRepository;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class ChargingSessionRepositoryTests {
    private readonly long driverId;
    private readonly long vehicleId;

    public ChargingSessionRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnChargingSession_WhenIdExists() {
        ChargingSessionRepository repository = new();
        DateTime sessionStartTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        ChargingSession testSession = new(
            0L, vehicleId, driverId, sessionStartTimestamp,
            new DateTime(2025, 6, 15, 16, 30, 0), "Airport Charger", "456 Airport Rd",
            34.05224000m, -118.24368000m, "DC Fast",
            15.00m, 90.00m, 55.00m, 50.00m,
            0.20m, 11.00m, 90, "Fleet Card",
            "RCP-001", "Fast charge session",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        ChargingSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.ChargingSessionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(sessionStartTimestamp, found.SessionStartTimestamp);
        Assert.Equal(new DateTime(2025, 6, 15, 16, 30, 0), found.SessionEndTimestamp);
        Assert.Equal("Airport Charger", found.ChargingStationName);
        Assert.Equal("456 Airport Rd", found.ChargingStationLocation);
        Assert.Equal(34.05224000m, found.Latitude);
        Assert.Equal(-118.24368000m, found.Longitude);
        Assert.Equal("DC Fast", found.ChargerType);
        Assert.Equal(15.00m, found.StartChargePercent);
        Assert.Equal(90.00m, found.EndChargePercent);
        Assert.Equal(55.00m, found.EnergyDeliveredKwh);
        Assert.Equal(50.00m, found.ChargingRateKw);
        Assert.Equal(0.20m, found.CostPerKwh);
        Assert.Equal(11.00m, found.TotalCost);
        Assert.Equal(90, found.SessionDurationMinutes);
        Assert.Equal("Fleet Card", found.PaymentMethod);
        Assert.Equal("RCP-001", found.ReceiptNumber);
        Assert.Equal("Fast charge session", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        ChargingSessionRepository repository = new();
        ChargingSession testSession = new(
            0L, vehicleId, null, DateTime.Now,
            null, null, null,
            null, null, null,
            null, null, null, null,
            null, null, null, null,
            null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        ChargingSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.ChargingSessionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.Null(found.SessionEndTimestamp);
        Assert.Null(found.ChargingStationName);
        Assert.Null(found.ChargingStationLocation);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.ChargerType);
        Assert.Null(found.StartChargePercent);
        Assert.Null(found.EndChargePercent);
        Assert.Null(found.EnergyDeliveredKwh);
        Assert.Null(found.ChargingRateKw);
        Assert.Null(found.CostPerKwh);
        Assert.Null(found.TotalCost);
        Assert.Null(found.SessionDurationMinutes);
        Assert.Null(found.PaymentMethod);
        Assert.Null(found.ReceiptNumber);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.SessionStartTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        ChargingSessionRepository repository = new();

        ChargingSession? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        ChargingSessionRepository repository = new();
        ChargingSession testSession = new(
            0L, vehicleId, driverId, DateTime.Now,
            new DateTime(2025, 1, 15, 12, 0, 0), "Mall Charger", "789 Mall Blvd",
            41.88220000m, -87.62740000m, "Level 1",
            30.00m, 70.00m, 30.00m, 3.50m,
            0.12m, 3.60m, 180, "Cash",
            "RCP-003", "Routine charge",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        List<ChargingSession> sessions = await repository.FindAllAsync();

        Assert.True(sessions.Count >= 1);

        bool found = false;
        foreach (ChargingSession session in sessions) {
            if (session.ChargingSessionId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyChargingSession_WhenIdExists() {
        ChargingSessionRepository repository = new();
        DateTime sessionStart = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        ChargingSession testSession = new(
            0L, vehicleId, driverId, sessionStart,
            sessionStart.AddHours(1), "Downtown Charger", "123 Main St",
            40.71278000m, -74.00594000m, "Level 2",
            20.00m, 80.00m, 45.00m, 7.20m,
            0.15m, 6.75m, 120, "Credit Card",
            "RCP-INI-001", "Initial session",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        DateTime sessionEnd = sessionStart.AddHours(2);
        ChargingSession updatedSession = new(
            insertedId, vehicleId, driverId, sessionStart,
            sessionEnd, "Downtown Charger", "123 Main St",
            40.71278000m, -74.00594000m, "Level 2",
            20.00m, 95.00m, 56.00m, 7.20m,
            0.15m, 8.40m, 150, "Credit Card",
            "RCP-002", "Completed session",
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSession);
        Assert.True(updateResult);

        ChargingSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.ChargingSessionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(sessionStart, found.SessionStartTimestamp);
        Assert.Equal(sessionEnd, found.SessionEndTimestamp);
        Assert.Equal("Downtown Charger", found.ChargingStationName);
        Assert.Equal("123 Main St", found.ChargingStationLocation);
        Assert.Equal(40.71278000m, found.Latitude);
        Assert.Equal(-74.00594000m, found.Longitude);
        Assert.Equal("Level 2", found.ChargerType);
        Assert.Equal(20.00m, found.StartChargePercent);
        Assert.Equal(95.00m, found.EndChargePercent);
        Assert.Equal(56.00m, found.EnergyDeliveredKwh);
        Assert.Equal(7.20m, found.ChargingRateKw);
        Assert.Equal(0.15m, found.CostPerKwh);
        Assert.Equal(8.40m, found.TotalCost);
        Assert.Equal(150, found.SessionDurationMinutes);
        Assert.Equal("Credit Card", found.PaymentMethod);
        Assert.Equal("RCP-002", found.ReceiptNumber);
        Assert.Equal("Completed session", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        ChargingSessionRepository repository = new();
        DateTime sessionStart = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        ChargingSession testSession = new(
            0L, vehicleId, driverId, sessionStart,
            sessionStart.AddHours(1), "Downtown Charger", "123 Main St",
            40.71278000m, -74.00594000m, "Level 2",
            20.00m, 80.00m, 45.00m, 7.20m,
            0.15m, 6.75m, 120, "Credit Card",
            "RCP-INI-001", "Initial session",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        DateTime updatedSessionStart = new(2026, 4, 1, 10, 0, 0);
        ChargingSession updatedSession = new(
            insertedId, vehicleId, null, updatedSessionStart,
            null, null, null,
            null, null, null,
            null, null, null, null,
            null, null, null, null,
            null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSession);
        Assert.True(updateResult);

        ChargingSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.ChargingSessionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.Equal(updatedSessionStart, found.SessionStartTimestamp);
        Assert.Null(found.SessionEndTimestamp);
        Assert.Null(found.ChargingStationName);
        Assert.Null(found.ChargingStationLocation);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.ChargerType);
        Assert.Null(found.StartChargePercent);
        Assert.Null(found.EndChargePercent);
        Assert.Null(found.EnergyDeliveredKwh);
        Assert.Null(found.ChargingRateKw);
        Assert.Null(found.CostPerKwh);
        Assert.Null(found.TotalCost);
        Assert.Null(found.SessionDurationMinutes);
        Assert.Null(found.PaymentMethod);
        Assert.Null(found.ReceiptNumber);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        ChargingSessionRepository repository = new();
        ChargingSession nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, DateTime.Now,
            new DateTime(2025, 1, 15, 14, 0, 0), "Unknown Charger", "999 Nowhere St",
            39.95230000m, -75.16370000m, "Level 2",
            25.00m, 85.00m, 40.00m, 6.00m,
            0.18m, 7.20m, 100, "Fleet Card",
            "RCP-999", "Test session",
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveChargingSession_WhenIdExists() {
        ChargingSessionRepository repository = new();
        ChargingSession testSession = new(
            0L, vehicleId, driverId, DateTime.Now,
            new DateTime(2025, 1, 15, 16, 0, 0), "Park Charger", "321 Park Ave",
            37.77490000m, -122.41940000m, "DC Fast",
            10.00m, 90.00m, 60.00m, 50.00m,
            0.25m, 15.00m, 60, "Credit Card",
            "RCP-004", "Quick charge",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        ChargingSession? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        ChargingSessionRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
