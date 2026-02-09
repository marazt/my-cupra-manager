using Management.Dtos;

namespace Management.Services;

public interface IVehicleService
{
    Task<(List<VehicleDto> Items, int TotalCount)> GetVehicles(int skip = 0, int take = 50);
    Task<VehicleDto> GetVehicle(Guid vehicleId);
    Task<VehicleDto> GetVehicle(string vin);
}
