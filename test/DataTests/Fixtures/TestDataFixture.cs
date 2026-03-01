namespace DataTests.Fixtures;

using System.Threading.Tasks;

using IAsyncLifetime = Xunit.IAsyncLifetime;
using ValueTask = System.Threading.Tasks.ValueTask;

public sealed class TestDataFixture : IAsyncLifetime {
    public TestDataFixture() { }

    private long organizationId;
    private long vehicleMakeId;
    private long sensorTypeId;
    private long maintenanceTypeId;
    private long fleetId;
    private long vehicleModelId;
    private long driverId;
    private long geofenceId;
    private long alertRuleId;
    private long systemUserId;
    private long vehicleId;
    private long tripId;
    private long vehicleSensorId;

    public async ValueTask InitializeAsync() {
        Task<long> organizationTask = TestDataFactory.InsertOrganizationAsync();
        Task<long> vehicleMakeTask = TestDataFactory.InsertVehicleMakeAsync();
        Task<long> sensorTypeTask = TestDataFactory.InsertSensorTypeAsync();
        Task<long> maintenanceTypeTask = TestDataFactory.InsertMaintenanceTypeAsync();

        vehicleMakeId = await vehicleMakeTask;
        Task<long> vehicleModelTask = TestDataFactory.InsertVehicleModelAsync(vehicleMakeId);

        organizationId = await organizationTask;
        Task<long> fleetTask = TestDataFactory.InsertFleetAsync(organizationId);
        Task<long> driverTask = TestDataFactory.InsertDriverAsync(organizationId);
        Task<long> geofenceTask = TestDataFactory.InsertGeofenceAsync(organizationId);
        Task<long> alertRuleTask = TestDataFactory.InsertAlertRuleAsync(organizationId);
        Task<long> systemUserTask = TestDataFactory.InsertSystemUserAsync(organizationId);

        vehicleModelId = await vehicleModelTask;
        fleetId = await fleetTask;
        Task<long> vehicleTask = TestDataFactory.InsertVehicleAsync(fleetId, vehicleModelId);

        sensorTypeId = await sensorTypeTask;
        driverId = await driverTask;

        vehicleId = await vehicleTask;
        Task<long> tripTask = TestDataFactory.InsertTripAsync(vehicleId, driverId);
        Task<long> vehicleSensorTask = TestDataFactory.InsertVehicleSensorAsync(vehicleId, sensorTypeId);

        maintenanceTypeId = await maintenanceTypeTask;
        geofenceId = await geofenceTask;
        alertRuleId = await alertRuleTask;
        systemUserId = await systemUserTask;
        tripId = await tripTask;
        vehicleSensorId = await vehicleSensorTask;
    }

    public async ValueTask DisposeAsync() {
        await TestDataFactory.DeleteOrganizationAsync(organizationId);

        Task sensorTypeDelTask = TestDataFactory.DeleteSensorTypeAsync(sensorTypeId);
        Task maintenanceTypeDelTask = TestDataFactory.DeleteMaintenanceTypeAsync(maintenanceTypeId);

        await TestDataFactory.DeleteVehicleModelAsync(vehicleModelId);

        Task vehicleMakeDelTask = TestDataFactory.DeleteVehicleMakeAsync(vehicleMakeId);

        await sensorTypeDelTask;
        await maintenanceTypeDelTask;

        await vehicleMakeDelTask;
    }

    public long GetOrganizationId() {
        return organizationId;
    }

    public long GetVehicleMakeId() {
        return vehicleMakeId;
    }

    public long GetSensorTypeId() {
        return sensorTypeId;
    }

    public long GetMaintenanceTypeId() {
        return maintenanceTypeId;
    }

    public long GetFleetId() {
        return fleetId;
    }

    public long GetVehicleModelId() {
        return vehicleModelId;
    }

    public long GetDriverId() {
        return driverId;
    }

    public long GetGeofenceId() {
        return geofenceId;
    }

    public long GetAlertRuleId() {
        return alertRuleId;
    }

    public long GetSystemUserId() {
        return systemUserId;
    }

    public long GetVehicleId() {
        return vehicleId;
    }

    public long GetTripId() {
        return tripId;
    }

    public long GetVehicleSensorId() {
        return vehicleSensorId;
    }
}
