namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using DiagnosticTroubleCode = Data.Models.DiagnosticTroubleCode;
using DiagnosticTroubleCodeRepository = Data.Services.DiagnosticTroubleCodeRepository;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class DiagnosticTroubleCodeRepositoryTests {
    private readonly long vehicleId;

    public DiagnosticTroubleCodeRepositoryTests(TestDataFixture testDataFixture) {
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnDiagnosticTroubleCode_WhenIdExists() {
        DiagnosticTroubleCodeRepository repository = new();

        DateTime clearedTimestamp = new(2025, 2, 10, 14, 30, 0);
        DateTime occurrenceTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0420", "Catalyst System Efficiency Below Threshold", "critical",
            occurrenceTimestamp, clearedTimestamp, true, 75000.50m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DtcId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal("P0420", found.DtcCode);
        Assert.Equal("Catalyst System Efficiency Below Threshold", found.DtcDescription);
        Assert.Equal("critical", found.DtcSeverity);
        Assert.Equal(occurrenceTimestamp, found.OccurrenceTimestamp);
        Assert.True(found.IsActive);
        Assert.Equal(clearedTimestamp, found.ClearedTimestamp);
        Assert.Equal(75000.50m, found.OdometerAtOccurrenceKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        DiagnosticTroubleCodeRepository repository = new();

        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0442", null, null,
            DateTime.Now, null, true, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DtcId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal("P0442", found.DtcCode);
        Assert.Null(found.DtcDescription);
        Assert.Null(found.DtcSeverity);
        Assert.True(found.IsActive);
        Assert.Null(found.ClearedTimestamp);
        Assert.Null(found.OdometerAtOccurrenceKm);
        Assert.NotEqual(DateTime.MinValue, found.OccurrenceTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        DiagnosticTroubleCodeRepository repository = new();

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        DiagnosticTroubleCodeRepository repository = new();

        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0301", "Cylinder 1 Misfire", "warning",
            DateTime.Now, new DateTime(2025, 1, 16, 8, 0, 0), false, 45000.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        List<DiagnosticTroubleCode> dtcs = await repository.FindAllAsync();

        Assert.True(dtcs.Count >= 1);

        bool found = false;
        foreach (DiagnosticTroubleCode dtc in dtcs) {
            if (dtc.DtcId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyDiagnosticTroubleCode_WhenIdExists() {
        DiagnosticTroubleCodeRepository repository = new();

        DateTime occurrenceTime = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0301", "Cylinder 1 Misfire", "warning",
            occurrenceTime, new DateTime(2025, 3, 10, 12, 0, 0), true, 50000.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        DateTime clearedTime = new(2025, 3, 15, 14, 30, 0);
        DiagnosticTroubleCode updatedDtc = new(
            insertedId, vehicleId, "P0301", "Cylinder 1 Misfire - Resolved", "info",
            occurrenceTime, clearedTime, false, 50500.00m, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedDtc);
        Assert.True(updateResult);

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DtcId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal("P0301", found.DtcCode);
        Assert.Equal("Cylinder 1 Misfire - Resolved", found.DtcDescription);
        Assert.Equal("info", found.DtcSeverity);
        Assert.Equal(occurrenceTime, found.OccurrenceTimestamp);
        Assert.False(found.IsActive);
        Assert.Equal(clearedTime, found.ClearedTimestamp);
        Assert.Equal(50500.00m, found.OdometerAtOccurrenceKm);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        DiagnosticTroubleCodeRepository repository = new();

        DateTime occurrenceTime = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0420", "Catalyst System Efficiency Below Threshold", "critical",
            occurrenceTime, new DateTime(2025, 4, 10, 10, 0, 0), true, 60000.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        DiagnosticTroubleCode updatedDtc = new(
            insertedId, vehicleId, "P0421", null, null,
            occurrenceTime, null, false, null, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedDtc);
        Assert.True(updateResult);

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DtcId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal("P0421", found.DtcCode);
        Assert.Null(found.DtcDescription);
        Assert.Null(found.DtcSeverity);
        Assert.False(found.IsActive);
        Assert.Null(found.ClearedTimestamp);
        Assert.Null(found.OdometerAtOccurrenceKm);
        Assert.Equal(occurrenceTime, found.OccurrenceTimestamp);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DiagnosticTroubleCodeRepository repository = new();
        DiagnosticTroubleCode nonExistent = new(
            long.MaxValue, long.MaxValue, "P0000", "Unknown Code", "info",
            DateTime.Now, new DateTime(2025, 1, 16, 8, 0, 0), false, 10000.00m, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveDiagnosticTroubleCode_WhenIdExists() {
        DiagnosticTroubleCodeRepository repository = new();

        DiagnosticTroubleCode testDtc = new(
            0L, vehicleId, "P0301", "Cylinder 1 Misfire", "warning",
            DateTime.Now, new DateTime(2025, 1, 16, 8, 0, 0), false, 48000.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDtc);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        DiagnosticTroubleCode? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DiagnosticTroubleCodeRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
