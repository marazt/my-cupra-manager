using Client.MyCupraModels;

namespace Management.Services;

public interface ISyncService
{
    Task<List<VehicleInfo>> GetVehicleInfos();
    Task<VehicleInfo> GetVehicleInfo(string vin);
    Task<List<(string Vin, ParkingPosition ParkingPosition)>> GetVehicleLocations();
    Task StoreVehicleInfos(List<VehicleInfo> vehicleInfos);
    Task StoreVehicleLocations(List<(string Vin, ParkingPosition ParkingPosition)> vehicleLocations);
    Task<List<(string Vin, List<VehicleTripDataModel> Trips)>> GetTrips(IntervalType intervalType = IntervalType.Custom, DateTime? from = null, DateTime? to = null);
    Task StoreTrips(List<(string Vin, List<VehicleTripDataModel> Trips)> vehicleTrips);
    Task UpdateTripsMileage(int currentMileage);
    Task SyncAllData(DateTime? from = null, DateTime? to = null);
}
