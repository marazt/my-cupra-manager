using AutoMapper;
using Core.Entities;
using Management.Dtos;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class VehicleService : IVehicleService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;

    public VehicleService(IMapper mapper, ManagementDbContext dbContext, ILogger<VehicleService> logger)
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<(List<VehicleDto> Items, int TotalCount)> GetVehicles(int skip = 0, int take = 50)
    {
        var vehicleEntities = _dbContext.Vehicles.OrderBy(e => e.Nickname);

        var subVehicleEntities = vehicleEntities
            .Skip(skip)
            .Take(take);

        var vehicles = subVehicleEntities
            .Select(e => _mapper.Map<VehicleEntity, VehicleDto>(e))
            .ToList();

        return (vehicles, vehicleEntities.Count());
    }

    public async Task<VehicleDto> GetVehicle(Guid vehicleId)
    {
        var vehicleEntity = _dbContext.Vehicles.First(e => e.Id == vehicleId);
        var vehicle = _mapper.Map<VehicleEntity, VehicleDto>(vehicleEntity);
        return vehicle;
    }

    public async Task<VehicleDto> GetVehicle(string vin)
    {
        var vehicleEntity = _dbContext.Vehicles.First(e => e.Vin == vin);
        var vehicle = _mapper.Map<VehicleEntity, VehicleDto>(vehicleEntity);
        return vehicle;
    }
}
