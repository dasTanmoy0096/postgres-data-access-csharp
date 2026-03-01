namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using VehicleSensor = Data.Models.VehicleSensor;
using VehicleSensorRepository = Data.Services.VehicleSensorRepository;

public sealed class VehicleSensorRepositoryTests {
    private readonly long sensorTypeId;
    private readonly long vehicleId;

    public VehicleSensorRepositoryTests(TestDataFixture testDataFixture) {
        sensorTypeId = testDataFixture.GetSensorTypeId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnVehicleSensor_WhenIdExists() {
        VehicleSensorRepository repository = new();

        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, "SN-002", "Honeywell",
            "TempSensor T3", new DateOnly(2025, 3, 10), new DateOnly(2025, 3, 10),
            new DateOnly(2026, 3, 10), 50.00m, true, new DateOnly(2026, 6, 10), "Test notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        VehicleSensor? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleSensorId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(sensorTypeId, found.SensorTypeId);
        Assert.Equal("SN-002", found.SensorSerialNumber);
        Assert.Equal("Honeywell", found.SensorManufacturer);
        Assert.Equal("TempSensor T3", found.SensorModel);
        Assert.Equal(new DateOnly(2025, 3, 10), found.InstallationDate);
        Assert.Equal(new DateOnly(2025, 3, 10), found.CalibrationDate);
        Assert.Equal(new DateOnly(2026, 3, 10), found.NextCalibrationDate);
        Assert.Equal(50.00m, found.SamplingRateHz);
        Assert.True(found.IsActive);
        Assert.Equal(new DateOnly(2026, 6, 10), found.DeactivationDate);
        Assert.Equal("Test notes", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        VehicleSensorRepository repository = new();
        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, null, null,
            null, null, null,
            null, null, true, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        VehicleSensor? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleSensorId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(sensorTypeId, found.SensorTypeId);
        Assert.Null(found.SensorSerialNumber);
        Assert.Null(found.SensorManufacturer);
        Assert.Null(found.SensorModel);
        Assert.Null(found.InstallationDate);
        Assert.Null(found.CalibrationDate);
        Assert.Null(found.NextCalibrationDate);
        Assert.Null(found.SamplingRateHz);
        Assert.True(found.IsActive);
        Assert.Null(found.DeactivationDate);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        VehicleSensorRepository repository = new();

        VehicleSensor? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        VehicleSensorRepository repository = new();

        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, "SN-FA-001", "Siemens",
            "Pressure Sensor P1", new DateOnly(2025, 2, 1), new DateOnly(2025, 2, 1),
            new DateOnly(2026, 2, 1), 75.00m, true, new DateOnly(2026, 8, 1), "FindAll test sensor",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        List<VehicleSensor> sensors = await repository.FindAllAsync();

        Assert.True(sensors.Count >= 1);

        bool found = false;
        foreach (VehicleSensor vehicleSensor in sensors) {
            if (vehicleSensor.VehicleSensorId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyVehicleSensor_WhenIdExists() {
        VehicleSensorRepository repository = new();

        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, "SN-003", "Bosch",
            "Accel V1", new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1),
            new DateOnly(2026, 1, 1), 100.00m, true, new DateOnly(2025, 12, 1), "Initial accelerometer notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        VehicleSensor updatedSensor = new(
            insertedId, vehicleId, sensorTypeId, "SN-003-UPD", "Honeywell",
            "Accel V2", new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 1),
            new DateOnly(2026, 6, 1), 200.00m, false, new DateOnly(2025, 12, 31),
            "Updated notes",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSensor);
        Assert.True(updateResult);

        VehicleSensor? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleSensorId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(sensorTypeId, found.SensorTypeId);
        Assert.Equal("SN-003-UPD", found.SensorSerialNumber);
        Assert.Equal("Honeywell", found.SensorManufacturer);
        Assert.Equal("Accel V2", found.SensorModel);
        Assert.Equal(new DateOnly(2025, 6, 1), found.InstallationDate);
        Assert.Equal(new DateOnly(2025, 6, 1), found.CalibrationDate);
        Assert.Equal(new DateOnly(2026, 6, 1), found.NextCalibrationDate);
        Assert.Equal(200.00m, found.SamplingRateHz);
        Assert.False(found.IsActive);
        Assert.Equal(new DateOnly(2025, 12, 31), found.DeactivationDate);
        Assert.Equal("Updated notes", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        VehicleSensorRepository repository = new();

        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, "SN-003", "Bosch",
            "Accel V1", new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1),
            new DateOnly(2026, 1, 1), 100.00m, true, new DateOnly(2025, 12, 1), "Initial accelerometer notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        VehicleSensor updatedSensor = new(
            insertedId, vehicleId, sensorTypeId, null, null,
            null, null, null,
            null, null, false, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSensor);
        Assert.True(updateResult);

        VehicleSensor? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleSensorId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(sensorTypeId, found.SensorTypeId);
        Assert.Null(found.SensorSerialNumber);
        Assert.Null(found.SensorManufacturer);
        Assert.Null(found.SensorModel);
        Assert.Null(found.InstallationDate);
        Assert.Null(found.CalibrationDate);
        Assert.Null(found.NextCalibrationDate);
        Assert.Null(found.SamplingRateHz);
        Assert.False(found.IsActive);
        Assert.Null(found.DeactivationDate);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleSensorRepository repository = new();
        VehicleSensor nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, "SN-NE-001", "Generic",
            "Unknown Model", new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1),
            new DateOnly(2026, 1, 1), 60.00m, true, new DateOnly(2026, 1, 1), "Non-existent sensor",
            DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveVehicleSensor_WhenIdExists() {
        VehicleSensorRepository repository = new();

        VehicleSensor testSensor = new(
            0L, vehicleId, sensorTypeId, "SN-DEL-001", "Delphi",
            "Vibration Sensor V1", new DateOnly(2025, 4, 1), new DateOnly(2025, 4, 1),
            new DateOnly(2026, 4, 1), 80.00m, true, new DateOnly(2026, 10, 1), "Sensor to be deleted",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensor);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        VehicleSensor? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleSensorRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
