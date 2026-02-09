using Management.Dtos;

namespace Management.Services;

public interface ILocationService
{
    Task<(List<LocationDto> Items, int TotalCount)> GetLocations(Guid vehicleId, int skip = 0, int take = 50);
    Task<LocationDto> GetLocation(Guid locationId);
}
