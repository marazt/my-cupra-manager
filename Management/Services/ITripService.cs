using Management.Dtos;

namespace Management.Services;

public interface ITripService
{
    Task<TripDto> UpdateTrip(TripDto trip);
    Task<(List<TripDto> Items, int TotalCount)> GetTrips(Guid vehicleId, DateTime? startDate, DateTime? endDate, int skip = 0, int take = 50);
    Task<TripDto> GetTrip(Guid tripId);
}
