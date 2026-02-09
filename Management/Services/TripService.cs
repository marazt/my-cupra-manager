using AutoMapper;
using Core.Entities;
using Management.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class TripService : ITripService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;

    public TripService(IMapper mapper, ManagementDbContext dbContext, ILogger<TripService> logger)
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<TripDto> UpdateTrip(TripDto trip)
    {
        var tripEntity = await _dbContext.Trips
            .Include(e => e.Vehicle)
            .Include(e => e.TripGroup)
            .FirstAsync(e => e.Id == trip.Id);

        tripEntity.Description = trip.Description;
        tripEntity.FuelAmount = trip.FuelAmount;
        tripEntity.FuelPrice = trip.FuelPrice;
        tripEntity.NumberOfTravellers = trip.NumberOfTravellers;
        tripEntity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        var updatedTrip = _mapper.Map<TripEntity, TripDto>(tripEntity);

        return updatedTrip;
    }

    public async Task<(List<TripDto> Items, int TotalCount)> GetTrips(Guid vehicleId, DateTime? startDate, DateTime? endDate, int skip = 0, int take = 50)
    {
        var tripEntities = _dbContext.Trips
            .Include(e => e.Vehicle)
            .Include(e => e.TripGroup)
            .Where(e => e.Vehicle.Id == vehicleId)
            .Where(e => startDate == null || e.ApproximateTripStartTimestamp >= startDate)
            .Where(e => endDate == null || e.ApproximateTripStartTimestamp <= endDate)
            .OrderByDescending(e => e.TripEndTimestamp);

        var subTripEntities = tripEntities.Skip(skip)
            .Take(take);

        var trips = subTripEntities.Select(e => _mapper.Map<TripEntity, TripDto>(e)).ToList();

        foreach (var trip in trips)
            trip.Locations = await _dbContext.Locations
                .Where(e => e.CreatedAt >= trip.ApproximateTripStartTimestamp && e.CreatedAt <= trip.TripEndTimestamp)
                .Select(e => _mapper.Map<LocationEntity, LocationDto>(e))
                .ToListAsync();

        return (trips, tripEntities.Count());
    }

    public async Task<TripDto> GetTrip(Guid tripId)
    {
        var tripEntity = _dbContext.Trips
            .Include(e => e.Vehicle)
            .Include(e => e.TripGroup)
            .First(e => e.Id == tripId);

        var trip = _mapper.Map<TripEntity, TripDto>(tripEntity);

        return trip;
    }
}
