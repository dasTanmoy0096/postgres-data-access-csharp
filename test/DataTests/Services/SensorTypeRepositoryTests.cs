namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using SensorType = Data.Models.SensorType;
using SensorTypeRepository = Data.Services.SensorTypeRepository;
using Task = System.Threading.Tasks.Task;

public sealed class SensorTypeRepositoryTests {
    public SensorTypeRepositoryTests() { }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnSensorType_WhenIdExists() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "Mechanical", "rpm", "INTEGER",
            0.0m, 10000.0m, "Test RPM sensor", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        try {
            SensorType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.SensorTypeId);
            Assert.Equal(uniqueName, found.SensorTypeName);
            Assert.Equal("Mechanical", found.SensorCategory);
            Assert.Equal("rpm", found.MeasurementUnit);
            Assert.Equal("INTEGER", found.DataType);
            Assert.Equal(0.0m, found.MinValue);
            Assert.Equal(10000.0m, found.MaxValue);
            Assert.Equal("Test RPM sensor", found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "Environmental", null, "FLOAT",
            null, null, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        try {
            SensorType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.SensorTypeId);
            Assert.Equal(uniqueName, found.SensorTypeName);
            Assert.Equal("Environmental", found.SensorCategory);
            Assert.Null(found.MeasurementUnit);
            Assert.Equal("FLOAT", found.DataType);
            Assert.Null(found.MinValue);
            Assert.Null(found.MaxValue);
            Assert.Null(found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        SensorTypeRepository repository = new();

        SensorType? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "Electrical", "celsius", "BOOLEAN",
            -50.00m, 200.00m, "FindAll sensor type", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        try {
            List<SensorType> sensorTypes = await repository.FindAllAsync();

            Assert.True(sensorTypes.Count >= 1);

            bool found = false;
            foreach (SensorType sensorType in sensorTypes) {
                if (sensorType.SensorTypeId == insertedId) {
                    found = true;
                    break;
                }
            }
            Assert.True(found);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifySensorType_WhenIdExists() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "Environmental", "celsius", "FLOAT",
            -40.0m, 85.0m, "Original description", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            SensorType updatedSensorType = new(
                insertedId, updatedName, "Mechanical", "bar", "DECIMAL",
                0.0m, 250.0m, "Updated pressure sensor", DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedSensorType);
            Assert.True(updateResult);

            SensorType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.SensorTypeId);
            Assert.Equal(updatedName, found.SensorTypeName);
            Assert.Equal("Mechanical", found.SensorCategory);
            Assert.Equal("bar", found.MeasurementUnit);
            Assert.Equal("DECIMAL", found.DataType);
            Assert.Equal(0.0m, found.MinValue);
            Assert.Equal(250.0m, found.MaxValue);
            Assert.Equal("Updated pressure sensor", found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "Environmental", "celsius", "FLOAT",
            -40.0m, 85.0m, "Original description", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            SensorType updatedSensorType = new(
                insertedId, updatedName, "Mechanical", null, "DECIMAL",
                null, null, null, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedSensorType);
            Assert.True(updateResult);

            SensorType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.SensorTypeId);
            Assert.Equal(updatedName, found.SensorTypeName);
            Assert.Equal("Mechanical", found.SensorCategory);
            Assert.Null(found.MeasurementUnit);
            Assert.Equal("DECIMAL", found.DataType);
            Assert.Null(found.MinValue);
            Assert.Null(found.MaxValue);
            Assert.Null(found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType nonExistent = new(
            long.MaxValue, uniqueName, "Environmental", "meters", "FLOAT",
            0.00m, 10000.00m, "Non-existent sensor type", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveSensorType_WhenIdExists() {
        SensorTypeRepository repository = new();
        string uniqueName = "TestSensor_" + Guid.NewGuid().ToString();
        SensorType testSensorType = new(
            0L, uniqueName, "GPS", "degrees", "FLOAT",
            -180.0m, 180.0m, "Test GPS sensor", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSensorType);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        SensorType? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        SensorTypeRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
