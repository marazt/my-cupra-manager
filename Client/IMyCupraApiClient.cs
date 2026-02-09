using Client.MyCupraModels;

namespace Client;

public interface IMyCupraApiClient
{
    Task<CARGarageListDataModel> GetConnection(string vin);
    Task<DepartureTimesGetResponseModel> GetDepartureTimes(string vin);
    Task<VehicleTripDataModel> GetLastDrivingDataTrip(string vin, IntervalType intervalType);
    Task<CARMaintenanceDataModel> GetMaintenance(string vin);
    Task<MeasurementEnginesDataModel> GetMeasurementsEngines(string vin);
    Task<CARMileageDataModel> GetMileage(string vin);
    Task<MyCarDataModel> GetMyCar(string vin);
    Task<VehiclePermissionsDataModel> GetPermissions(string vin);
    Task<RelationStatusDataModel> GetRelationStatus(string vin);
    Task<CARSpecsDataModel> GetSpecifications(string vin);
    Task<CARStatusDataModel> GetStatus(string vin);
    Task<VehicleTripDataModelContainer> GetVehicleTripDrivingData(string vin, IntervalType intervalType, DateTime from, DateTime? to);
    Task<VehicleRangesDataModel> GetVehicleRanges(string vin);
    Task<CARGarageListDataModel> GetVehicles();
    Task<VehicleDataModel> GetVehicle(string vin);
    Task<WarningsListDataModel> GetWarningLights(string vin);
    Task<ParkingPosition> GetParkingPosition(string vin);
}
