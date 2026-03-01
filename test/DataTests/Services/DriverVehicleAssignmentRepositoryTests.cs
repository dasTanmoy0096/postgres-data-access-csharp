namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using DriverVehicleAssignment = Data.Models.DriverVehicleAssignment;
using DriverVehicleAssignmentRepository = Data.Services.DriverVehicleAssignmentRepository;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class DriverVehicleAssignmentRepositoryTests {
    private readonly long driverId;
    private readonly long vehicleId;

    public DriverVehicleAssignmentRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnDriverVehicleAssignment_WhenIdExists() {
        DriverVehicleAssignmentRepository repository = new();

        DateTime startTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DateTime endTimestamp = new(2025, 6, 15, 17, 0, 0);
        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, startTimestamp, endTimestamp, true, "Primary assignment", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        DriverVehicleAssignment? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AssignmentId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.True(found.IsPrimaryDriver);
        Assert.Equal(endTimestamp, found.AssignmentEndTimestamp);
        Assert.Equal("Primary assignment", found.Notes);
        Assert.Equal(startTimestamp, found.AssignmentStartTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        DriverVehicleAssignmentRepository repository = new();

        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, DateTime.Now, null, true, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        DriverVehicleAssignment? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AssignmentId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.True(found.IsPrimaryDriver);
        Assert.Null(found.AssignmentEndTimestamp);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.AssignmentStartTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        DriverVehicleAssignmentRepository repository = new();

        DriverVehicleAssignment? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        DriverVehicleAssignmentRepository repository = new();

        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, DateTime.Now, new DateTime(2025, 6, 15, 17, 0, 0), false, "Fleet rotation assignment", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        List<DriverVehicleAssignment> assignments = await repository.FindAllAsync();

        Assert.True(assignments.Count >= 1);

        bool found = false;
        foreach (DriverVehicleAssignment assignment in assignments) {
            if (assignment.AssignmentId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyDriverVehicleAssignment_WhenIdExists() {
        DriverVehicleAssignmentRepository repository = new();

        DateTime startTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, startTimestamp, new DateTime(2025, 6, 15, 17, 0, 0), true, "Initial assignment notes", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        DateTime endTimestamp = new(2025, 6, 20, 17, 0, 0);
        DriverVehicleAssignment updatedAssignment = new(
            insertedId, driverId, vehicleId, startTimestamp, endTimestamp, false,
            "Assignment ended", DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedAssignment);
        Assert.True(updateResult);

        DriverVehicleAssignment? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AssignmentId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(startTimestamp, found.AssignmentStartTimestamp);
        Assert.False(found.IsPrimaryDriver);
        Assert.Equal(endTimestamp, found.AssignmentEndTimestamp);
        Assert.Equal("Assignment ended", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        DriverVehicleAssignmentRepository repository = new();

        DateTime startTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, startTimestamp, new DateTime(2025, 6, 15, 17, 0, 0), true, "Initial assignment notes", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        DriverVehicleAssignment updatedAssignment = new(
            insertedId, driverId, vehicleId, startTimestamp, null, false,
            null, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedAssignment);
        Assert.True(updateResult);

        DriverVehicleAssignment? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AssignmentId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(startTimestamp, found.AssignmentStartTimestamp);
        Assert.False(found.IsPrimaryDriver);
        Assert.Null(found.AssignmentEndTimestamp);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverVehicleAssignmentRepository repository = new();
        DriverVehicleAssignment nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, DateTime.Now, new DateTime(2025, 6, 15, 17, 0, 0), false, "Non-existent assignment",
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveDriverVehicleAssignment_WhenIdExists() {
        DriverVehicleAssignmentRepository repository = new();

        DriverVehicleAssignment testAssignment = new(
            0L, driverId, vehicleId, DateTime.Now, new DateTime(2025, 6, 15, 17, 0, 0), true, "Temporary assignment", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAssignment);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        DriverVehicleAssignment? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverVehicleAssignmentRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
