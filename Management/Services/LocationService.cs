using AutoMapper;
using Core.Entities;
using Management.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class LocationService : ILocationService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;

    public LocationService(IMapper mapper, ManagementDbContext dbContext, ILogger<LocationService> logger)
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<(List<LocationDto> Items, int TotalCount)> GetLocations(Guid vehicleId, int skip = 0, int take = 50)
    {
        var locationEntities = _dbContext
            .Locations
            .Include(e => e.Vehicle)
            .Where(e => e.Vehicle.Id == vehicleId)
            .OrderByDescending(e => e.CreatedAt);

        var subLocationEntities = locationEntities.Skip(skip).Take(take);

        var locations = subLocationEntities.Select(e => _mapper.Map<LocationEntity, LocationDto>(e)).ToList();
        return (locations, locationEntities.Count());
    }

    public async Task<LocationDto> GetLocation(Guid locationId)
    {
        var locationEntity = _dbContext.Locations.First(e => e.Id == locationId);
        var location = _mapper.Map<LocationEntity, LocationDto>(locationEntity);
        return location;
    }
}
