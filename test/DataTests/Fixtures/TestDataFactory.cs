namespace DataTests.Fixtures;

using System.Threading.Tasks;

using AlertRule = Data.Models.AlertRule;
using AlertRuleRepository = Data.Services.AlertRuleRepository;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Driver = Data.Models.Driver;
using DriverRepository = Data.Services.DriverRepository;
using Fleet = Data.Models.Fleet;
using FleetRepository = Data.Services.FleetRepository;
using Geofence = Data.Models.Geofence;
using GeofenceRepository = Data.Services.GeofenceRepository;
using Guid = System.Guid;
using MaintenanceType = Data.Models.MaintenanceType;
using MaintenanceTypeRepository = Data.Services.MaintenanceTypeRepository;
using Organization = Data.Models.Organization;
using OrganizationRepository = Data.Services.OrganizationRepository;
using SensorType = Data.Models.SensorType;
using SensorTypeRepository = Data.Services.SensorTypeRepository;
using SystemUser = Data.Models.SystemUser;
using SystemUserRepository = Data.Services.SystemUserRepository;
using Trip = Data.Models.Trip;
using TripRepository = Data.Services.TripRepository;
using Vehicle = Data.Models.Vehicle;
using VehicleMake = Data.Models.VehicleMake;
using VehicleMakeRepository = Data.Services.VehicleMakeRepository;
using VehicleModel = Data.Models.VehicleModel;
using VehicleModelRepository = Data.Services.VehicleModelRepository;
using VehicleRepository = Data.Services.VehicleRepository;
using VehicleSensor = Data.Models.VehicleSensor;
using VehicleSensorRepository = Data.Services.VehicleSensorRepository;

public sealed class TestDataFactory {
    private TestDataFactory() { }

    // Insert methods

    public static async Task<long> InsertOrganizationAsync() {
        OrganizationRepository repository = new();
        string uniqueId = Guid.NewGuid().ToString();
        Organization model = new(
            0L, "Test Org", "TEST_" + uniqueId, "Technology", "US", "UTC",
            "test_" + uniqueId + "@example.com", "+1-555-0100", "123 Test Street", "Suite 100",
            "TestCity", "TestState", "10001",
            true, DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertVehicleMakeAsync() {
        VehicleMakeRepository repository = new();
        VehicleMake model = new(
            0L, "TestMake_" + Guid.NewGuid().ToString(), "Japan", DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertSensorTypeAsync() {
        SensorTypeRepository repository = new();
        SensorType model = new(
            0L, "TestSensor_" + Guid.NewGuid().ToString(), "Test", "units", "numeric",
            -100.00m, 1000.00m, "Test sensor type description", DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertMaintenanceTypeAsync() {
        MaintenanceTypeRepository repository = new();
        MaintenanceType model = new(
            0L, "TestMaint_" + Guid.NewGuid().ToString(), "Preventive",
            10000, 12, 250.00m, "Test maintenance type description", DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertFleetAsync(long organizationId) {
        FleetRepository repository = new();
        Fleet model = new(
            0L, organizationId, "Test Fleet", "TEST_" + Guid.NewGuid().ToString(), "Delivery",
            "Test fleet description", "Test Manager", "manager@example.com", "+1-555-0200",
            true, DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertVehicleModelAsync(long vehicleMakeId) {
        VehicleModelRepository repository = new();
        VehicleModel model = new(
            0L, vehicleMakeId, "TestModel_" + Guid.NewGuid().ToString(), 2025, "Sedan",
            "Gasoline", 2.00m, "Automatic", "FWD", 5,
            0.50m, 1500.00m, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertDriverAsync(long organizationId) {
        DriverRepository repository = new();
        string uniqueId = Guid.NewGuid().ToString();
        Driver model = new(
            0L, organizationId, "DRV_" + uniqueId, "Test", "Driver",
            new DateOnly(1990, 5, 15), "DL_" + uniqueId[..8], "Class C", "US",
            new DateOnly(2028, 12, 31), "+1-555-0300", "driver_" + uniqueId + "@example.com",
            "456 Driver Lane", "Apt 1A", "DriverCity", "DriverState", "20001",
            new DateOnly(2020, 1, 15), new DateOnly(2025, 6, 30),
            true, "Test driver", DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertGeofenceAsync(long organizationId) {
        GeofenceRepository repository = new();
        Geofence model = new(
            0L, organizationId, "TestGeo_" + Guid.NewGuid().ToString(), "circle",
            40.71278000m, -74.00594000m, 500.00m,
            "40.7128,-74.0060;40.7138,-74.0050;40.7118,-74.0070", "Test geofence zone",
            true, DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertAlertRuleAsync(long organizationId) {
        AlertRuleRepository repository = new();
        AlertRule model = new(
            0L, organizationId, "TestRule_" + Guid.NewGuid().ToString(), "threshold", "safety",
            "speed > 120", 120.00m, "high",
            "Test alert rule for speed monitoring", true, DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertSystemUserAsync(long organizationId) {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        SystemUser model = new(
            0L, organizationId, uniqueUsername, uniqueUsername + "@example.com", "hashedpass123",
            "Test", "User", "admin", "+1-555-0400",
            true, new DateTime(2025, 1, 15, 10, 30, 0), 0, new DateTime(2025, 2, 1, 0, 0, 0), new DateTime(2025, 1, 10, 8, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertVehicleAsync(long fleetId, long vehicleModelId) {
        VehicleRepository repository = new();
        string uniqueId = Guid.NewGuid().ToString().Replace("-", "");
        Vehicle model = new(
            0L, fleetId, vehicleModelId, uniqueId[..17], "TST-" + uniqueId[..8],
            "REG-" + uniqueId[..6], "US", new DateOnly(2027, 12, 31), new DateOnly(2024, 6, 15),
            35000.00m, 0.00m, 0.00m, 65.00m, 75.00m, "White",
            "active", true, new DateOnly(2026, 12, 31), "End of service life", "Test vehicle",
            DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertTripAsync(long vehicleId, long driverId) {
        TripRepository repository = new();
        Trip model = new(
            0L, vehicleId, driverId, DateTime.Now, DateTime.Now,
            40.71278000m, -74.00594000m, 40.73061000m, -73.93524000m,
            15000.00m, 15045.50m, 45.50m, 55, 49.60m, 88.50m,
            8, 4.20m, 12.50m, "Delivery", "in_progress",
            DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    public static async Task<long> InsertVehicleSensorAsync(long vehicleId, long sensorTypeId) {
        VehicleSensorRepository repository = new();
        VehicleSensor model = new(
            0L, vehicleId, sensorTypeId, "SN_" + Guid.NewGuid().ToString()[..8], "TestManufacturer",
            "TestModel", new DateOnly(2024, 1, 15), new DateOnly(2024, 6, 15), new DateOnly(2025, 6, 15), 100.00m,
            true, new DateOnly(2025, 12, 31), "Test vehicle sensor",
            DateTime.MinValue, DateTime.MinValue
        );
        long id = await repository.InsertAsync(model);
        return id;
    }

    // Delete methods

    public static async Task<bool> DeleteOrganizationAsync(long id) {
        OrganizationRepository repository = new();
        bool deleted = await repository.DeleteByIdAsync(id);
        return deleted;
    }

    public static async Task<bool> DeleteVehicleMakeAsync(long id) {
        VehicleMakeRepository repository = new();
        bool deleted = await repository.DeleteByIdAsync(id);
        return deleted;
    }

    public static async Task<bool> DeleteSensorTypeAsync(long id) {
        SensorTypeRepository repository = new();
        bool deleted = await repository.DeleteByIdAsync(id);
        return deleted;
    }

    public static async Task<bool> DeleteMaintenanceTypeAsync(long id) {
        MaintenanceTypeRepository repository = new();
        bool deleted = await repository.DeleteByIdAsync(id);
        return deleted;
    }

    public static async Task<bool> DeleteVehicleModelAsync(long id) {
        VehicleModelRepository repository = new();
        bool deleted = await repository.DeleteByIdAsync(id);
        return deleted;
    }
}
