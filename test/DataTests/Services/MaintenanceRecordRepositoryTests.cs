namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using MaintenanceRecord = Data.Models.MaintenanceRecord;
using MaintenanceRecordRepository = Data.Services.MaintenanceRecordRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class MaintenanceRecordRepositoryTests {
    private readonly long maintenanceTypeId;
    private readonly long vehicleId;

    public MaintenanceRecordRepositoryTests(TestDataFixture testDataFixture) {
        maintenanceTypeId = testDataFixture.GetMaintenanceTypeId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnMaintenanceRecord_WhenIdExists() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 5),
            50000.00m, 1200.00m,
            "AutoCare Plus", "+1-555-1234",
            150.00m, 320.00m, 470.00m,
            "Full engine service", "Oil filter, spark plugs",
            60000.00m, new DateOnly(2025, 12, 1),
            "completed",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        MaintenanceRecord? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.MaintenanceRecordId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(maintenanceTypeId, found.MaintenanceTypeId);
        Assert.Equal(new DateOnly(2025, 6, 1), found.ScheduledDate);
        Assert.Equal(new DateOnly(2025, 6, 5), found.CompletedDate);
        Assert.Equal(50000.00m, found.OdometerAtServiceKm);
        Assert.Equal(1200.00m, found.EngineHoursAtService);
        Assert.Equal("AutoCare Plus", found.ServiceProviderName);
        Assert.Equal("+1-555-1234", found.ServiceProviderContact);
        Assert.Equal(150.00m, found.LaborCost);
        Assert.Equal(320.00m, found.PartsCost);
        Assert.Equal(470.00m, found.TotalCost);
        Assert.Equal("Full engine service", found.ServiceDescription);
        Assert.Equal("Oil filter, spark plugs", found.PartsReplaced);
        Assert.Equal(60000.00m, found.NextServiceDueKm);
        Assert.Equal(new DateOnly(2025, 12, 1), found.NextServiceDueDate);
        Assert.Equal("completed", found.Status);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            null, null, null, null,
            null, null,
            null, null, null, null, null,
            null, null, "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        MaintenanceRecord? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.MaintenanceRecordId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(maintenanceTypeId, found.MaintenanceTypeId);
        Assert.Null(found.ScheduledDate);
        Assert.Null(found.CompletedDate);
        Assert.Null(found.OdometerAtServiceKm);
        Assert.Null(found.EngineHoursAtService);
        Assert.Null(found.ServiceProviderName);
        Assert.Null(found.ServiceProviderContact);
        Assert.Null(found.LaborCost);
        Assert.Null(found.PartsCost);
        Assert.Null(found.TotalCost);
        Assert.Null(found.ServiceDescription);
        Assert.Null(found.PartsReplaced);
        Assert.Null(found.NextServiceDueKm);
        Assert.Null(found.NextServiceDueDate);
        Assert.Equal("scheduled", found.Status);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 7, 1), new DateOnly(2025, 7, 3),
            52000.00m, 1150.00m,
            "Fleet Maintenance Co", "+1-555-4321",
            120.00m, 250.00m, 370.00m, "Brake inspection", "Brake pads",
            58000.00m, new DateOnly(2025, 10, 1), "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        List<MaintenanceRecord> records = await repository.FindAllAsync();

        Assert.True(records.Count >= 1);

        bool found = false;
        foreach (MaintenanceRecord maintenanceRecord in records) {
            if (maintenanceRecord.MaintenanceRecordId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyMaintenanceRecord_WhenIdExists() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 3),
            50000.00m, 1050.00m,
            "AutoCare Plus", "+1-555-1234",
            100.00m, 80.00m, 180.00m, "Scheduled oil change", "None",
            55000.00m, new DateOnly(2025, 9, 1), "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        MaintenanceRecord updatedRecord = new(
            insertedId, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 10),
            50000.00m, 1200.00m,
            "QuickFix Auto", "+1-555-9876",
            200.00m, 150.00m, 350.00m,
            "Oil change and inspection", "Oil filter",
            60000.00m, new DateOnly(2025, 12, 10),
            "completed",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedRecord);
        Assert.True(updateResult);

        MaintenanceRecord? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.MaintenanceRecordId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(maintenanceTypeId, found.MaintenanceTypeId);
        Assert.Equal(new DateOnly(2025, 6, 1), found.ScheduledDate);
        Assert.Equal(new DateOnly(2025, 6, 10), found.CompletedDate);
        Assert.Equal(50000.00m, found.OdometerAtServiceKm);
        Assert.Equal(1200.00m, found.EngineHoursAtService);
        Assert.Equal("QuickFix Auto", found.ServiceProviderName);
        Assert.Equal("+1-555-9876", found.ServiceProviderContact);
        Assert.Equal(200.00m, found.LaborCost);
        Assert.Equal(150.00m, found.PartsCost);
        Assert.Equal(350.00m, found.TotalCost);
        Assert.Equal("Oil change and inspection", found.ServiceDescription);
        Assert.Equal("Oil filter", found.PartsReplaced);
        Assert.Equal(60000.00m, found.NextServiceDueKm);
        Assert.Equal(new DateOnly(2025, 12, 10), found.NextServiceDueDate);
        Assert.Equal("completed", found.Status);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 3),
            50000.00m, 1050.00m,
            "AutoCare Plus", "+1-555-1234",
            100.00m, 80.00m, 180.00m, "Scheduled oil change", "None",
            55000.00m, new DateOnly(2025, 9, 1), "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        MaintenanceRecord updatedRecord = new(
            insertedId, vehicleId, maintenanceTypeId,
            null, null, null, null,
            null, null,
            null, null, null, null, null,
            null, null, "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedRecord);
        Assert.True(updateResult);

        MaintenanceRecord? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.MaintenanceRecordId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(maintenanceTypeId, found.MaintenanceTypeId);
        Assert.Null(found.ScheduledDate);
        Assert.Null(found.CompletedDate);
        Assert.Null(found.OdometerAtServiceKm);
        Assert.Null(found.EngineHoursAtService);
        Assert.Null(found.ServiceProviderName);
        Assert.Null(found.ServiceProviderContact);
        Assert.Null(found.LaborCost);
        Assert.Null(found.PartsCost);
        Assert.Null(found.TotalCost);
        Assert.Null(found.ServiceDescription);
        Assert.Null(found.PartsReplaced);
        Assert.Null(found.NextServiceDueKm);
        Assert.Null(found.NextServiceDueDate);
        Assert.Equal("in_progress", found.Status);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        MaintenanceRecordRepository repository = new();
        MaintenanceRecord nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue,
            new DateOnly(2025, 8, 1), new DateOnly(2025, 8, 5), 60000.00m, 1300.00m,
            "AutoFix Shop", "+1-555-0000",
            80.00m, 100.00m, 180.00m, "Tire rotation", "None",
            65000.00m, new DateOnly(2025, 11, 1), "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveMaintenanceRecord_WhenIdExists() {
        MaintenanceRecordRepository repository = new();

        MaintenanceRecord testRecord = new(
            0L, vehicleId, maintenanceTypeId,
            new DateOnly(2025, 5, 15), new DateOnly(2025, 5, 16),
            48000.00m, 1050.00m,
            "Precision Auto", "+1-555-8888",
            90.00m, 180.00m, 270.00m, "Air filter replacement", "Air filter",
            54000.00m, new DateOnly(2025, 8, 15), "scheduled",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRecord);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        MaintenanceRecord? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        MaintenanceRecordRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
