namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Geofence = Data.Models.Geofence;
using GeofenceRepository = Data.Services.GeofenceRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class GeofenceRepositoryTests {
    private readonly long organizationId;

    public GeofenceRepositoryTests(TestDataFixture testDataFixture) {
        organizationId = testDataFixture.GetOrganizationId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnGeofence_WhenIdExists() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "Find Test Zone", "POLYGON",
            51.5074m, -0.1278m, 1000.00m,
            "51.5,-0.1;51.6,-0.1;51.6,-0.2", "A test geofence",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        Geofence? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Find Test Zone", found.GeofenceName);
        Assert.Equal("POLYGON", found.GeofenceType);
        Assert.Equal(51.5074m, found.CenterLatitude);
        Assert.Equal(-0.1278m, found.CenterLongitude);
        Assert.Equal(1000.00m, found.RadiusMeters);
        Assert.Equal("51.5,-0.1;51.6,-0.1;51.6,-0.2", found.PolygonCoordinates);
        Assert.Equal("A test geofence", found.Description);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "Null Test Zone", "CIRCLE",
            null, null, null, null, null,
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        Geofence? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Null Test Zone", found.GeofenceName);
        Assert.Equal("CIRCLE", found.GeofenceType);
        Assert.Null(found.CenterLatitude);
        Assert.Null(found.CenterLongitude);
        Assert.Null(found.RadiusMeters);
        Assert.Null(found.PolygonCoordinates);
        Assert.Null(found.Description);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        GeofenceRepository repository = new();

        Geofence? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "FindAll Test Zone", "CIRCLE",
            34.0522m, -118.2437m, 750.00m, "34.0522,-118.2437;34.0532,-118.2427", "FindAll test geofence",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        List<Geofence> geofences = await repository.FindAllAsync();

        Assert.True(geofences.Count >= 1);

        bool found = false;
        foreach (Geofence geofence in geofences) {
            if (geofence.GeofenceId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyGeofence_WhenIdExists() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "Original Zone", "CIRCLE",
            40.7128m, -74.0060m, 500.00m, "40.7128,-74.0060;40.7138,-74.0050", "Original description",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        Geofence updatedGeofence = new(
            insertedId, organizationId, "Updated Zone", "POLYGON",
            51.5074m, -0.1278m, 2000.00m,
            "51.5,-0.1;51.6,-0.2", "Updated description",
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedGeofence);
        Assert.True(updateResult);

        Geofence? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Updated Zone", found.GeofenceName);
        Assert.Equal("POLYGON", found.GeofenceType);
        Assert.Equal(51.5074m, found.CenterLatitude);
        Assert.Equal(-0.1278m, found.CenterLongitude);
        Assert.Equal(2000.00m, found.RadiusMeters);
        Assert.Equal("51.5,-0.1;51.6,-0.2", found.PolygonCoordinates);
        Assert.Equal("Updated description", found.Description);
        Assert.False(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "Original Zone", "CIRCLE",
            40.7128m, -74.0060m, 500.00m, "40.7128,-74.0060;40.7138,-74.0050", "Original description",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        Geofence updatedGeofence = new(
            insertedId, organizationId, "Updated Zone", "POLYGON",
            null, null, null,
            null, null,
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedGeofence);
        Assert.True(updateResult);

        Geofence? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.GeofenceId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Updated Zone", found.GeofenceName);
        Assert.Equal("POLYGON", found.GeofenceType);
        Assert.Null(found.CenterLatitude);
        Assert.Null(found.CenterLongitude);
        Assert.Null(found.RadiusMeters);
        Assert.Null(found.PolygonCoordinates);
        Assert.Null(found.Description);
        Assert.False(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GeofenceRepository repository = new();
        Geofence nonExistent = new(
            long.MaxValue, long.MaxValue, "Non-Existent", "CIRCLE",
            48.8566m, 2.3522m, 300.00m, "48.8566,2.3522;48.8576,2.3532", "Non-existent geofence",
            true, DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveGeofence_WhenIdExists() {
        GeofenceRepository repository = new();
        Geofence testGeofence = new(
            0L, organizationId, "Delete Test Zone", "CIRCLE",
            35.6762m, 139.6503m, 1000.00m, "35.6762,139.6503;35.6772,139.6513", "Delete test geofence",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testGeofence);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Geofence? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        GeofenceRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
