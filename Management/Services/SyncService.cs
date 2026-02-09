using AutoMapper;
using Client;
using Client.MyCupraModels;
using Core.Entities;
using Core.Enums;
using Core.Utils;
using Management.Dtos;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class SyncService : ISyncService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;
    private readonly AppConfigDto _appConfig;
    private readonly IMyCupraApiClient _myCupraApiClient;

    public SyncService(
        IMapper mapper,
        ManagementDbContext dbContext,
        IMyCupraApiClient myCupraApiClient,
        AppConfigDto appConfig,
        ILogger<SyncService> logger
    )
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _myCupraApiClient = myCupraApiClient;
        _logger = logger;
        _appConfig = appConfig;
    }

    public async Task<List<VehicleInfo>> GetVehicleInfos()
    {
        var vehicles = await _myCupraApiClient.GetVehicles();

        var vehicleInfoTasks = vehicles.Vehicles.Select(async vehicle =>
        {
            var vehicleInfo = new VehicleInfo
            {
                Overview = vehicle,
                Mileage = await _myCupraApiClient.GetMileage(vehicle.Vin),
                Specifications = await _myCupraApiClient.GetSpecifications(vehicle.Vin),
                Status = await _myCupraApiClient.GetStatus(vehicle.Vin),
                ShortTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, IntervalType.Custom, DateTime.Now.AddDays(-21).StartOfDay(),
                    DateTime.Now.AddDays(1).StartOfDay())).Data.VehicleTripDataModels(),
                // LongTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, TripType.Long, null, null)).Trips,
                // CyclicTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, TripType.Cyclic, null, null)).Trips,
                Ranges = await _myCupraApiClient.GetVehicleRanges(vehicle.Vin),
                WarningLights = await _myCupraApiClient.GetWarningLights(vehicle.Vin),
                ParkingPosition = await _myCupraApiClient.GetParkingPosition(vehicle.Vin)
            };
            return vehicleInfo;
        });

        var results = await Task.WhenAll(vehicleInfoTasks);
        return results.ToList();
    }

    public async Task<VehicleInfo> GetVehicleInfo(string vin)
    {
        var vehicle = await _myCupraApiClient.GetVehicle(vin);
        var vehicleInfo = new VehicleInfo
        {
            Overview = vehicle,
            Mileage = await _myCupraApiClient.GetMileage(vehicle.Vin),
            Specifications = await _myCupraApiClient.GetSpecifications(vehicle.Vin),
            Status = await _myCupraApiClient.GetStatus(vehicle.Vin),
            ShortTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, IntervalType.Custom, DateTime.Now.AddDays(-21).StartOfDay(),
                DateTime.Now.AddDays(1).StartOfDay())).Data.VehicleTripDataModels(),
            // LongTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, IntervalType.Long, null, null)).Trips,
            // CyclicTrips = (await _myCupraApiClient.GetVehicleTripDrivingData(vehicle.Vin, IntervalType.Cyclic, null, null)).Trips,
            Ranges = await _myCupraApiClient.GetVehicleRanges(vehicle.Vin),
            WarningLights = await _myCupraApiClient.GetWarningLights(vehicle.Vin),
            ParkingPosition = await _myCupraApiClient.GetParkingPosition(vehicle.Vin)
        };


        return vehicleInfo;
    }

    public async Task<List<(string Vin, ParkingPosition ParkingPosition)>> GetVehicleLocations()
    {
        var vehicles = await _myCupraApiClient.GetVehicles();

        var locationsTasks = vehicles.Vehicles.Select(async vehicle =>
        {
            var location = await _myCupraApiClient.GetParkingPosition(vehicle.Vin);
            return (vehicle.Vin, location);
        });

        var results = await Task.WhenAll(locationsTasks);
        return results.ToList();
    }

    public async Task StoreVehicleInfos(List<VehicleInfo> vehicleInfos)
    {
        foreach (var vehicleInfo in vehicleInfos)
        {
            var vehicleEntity = _dbContext.Vehicles.FirstOrDefault(v => v.Vin == vehicleInfo.Overview.Vin); // TODO: spatny db config
            if (vehicleEntity == null)
            {
                vehicleEntity = _dbContext.Vehicles.Add(_mapper.Map<VehicleInfo, VehicleEntity>(vehicleInfo)).Entity;
            }
            else
            {
                vehicleEntity.Nickname = vehicleInfo.Overview.VehicleNickname;
                vehicleEntity.UpdatedAt = DateTime.UtcNow;
            }

            var locationEntity = _mapper.Map<VehicleInfo, LocationEntity>(vehicleInfo);
            locationEntity.Vehicle = vehicleEntity;
            _dbContext.Locations.Add(locationEntity);

            foreach (var trip in vehicleInfo.ShortTrips)
            {
                var tripEntity = _dbContext.Trips.FirstOrDefault(t => t.TripId == trip.TripId);
                if (tripEntity == null)
                {
                    tripEntity = _mapper.Map<VehicleTripDataModel, TripEntity>(trip);
                    tripEntity.Vehicle = vehicleEntity;
                    _dbContext.Trips.Add(tripEntity);
                }
            }
        }

        _dbContext.Updates.Add(new UpdateEntity
        {
            UpdateType = UpdateType.VehicleInfo
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task StoreVehicleLocations(List<(string Vin, ParkingPosition ParkingPosition)> vehicleLocations)
    {
        foreach (var vehicleLocation in vehicleLocations)
        {
            var vehicle = _dbContext.Vehicles.FirstOrDefault(v => v.Vin == vehicleLocation.Vin);
            if (vehicle != null)
            {
                var locationEntity = _mapper.Map<ParkingPosition, LocationEntity>(vehicleLocation.ParkingPosition);
                locationEntity.Vehicle = vehicle;
                _dbContext.Locations.Add(locationEntity);
            }
        }

        _dbContext.Updates.Add(new UpdateEntity
        {
            UpdateType = UpdateType.Location
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<(string Vin, List<VehicleTripDataModel> Trips)>> GetTrips(IntervalType intervalType = IntervalType.Custom, DateTime? from = null, DateTime? to = null)
    {
        var vehicles = await _myCupraApiClient.GetVehicles();

        var tripTasks = vehicles.Vehicles.Select(async vehicle =>
        {
            var trips = await _myCupraApiClient.GetVehicleTripDrivingData(
                vehicle.Vin,
                intervalType,
                from ?? DateTime.Now.AddDays(-21).StartOfDay(),
                to ?? DateTime.Now.AddDays(+1).StartOfDay()
                );
            return (vehicle.Vin, trips.Data.VehicleTripDataModels());
        });

        var results = await Task.WhenAll(tripTasks);
        return results.ToList();
    }

    public async Task StoreTrips(List<(string Vin, List<VehicleTripDataModel> Trips)> vehicleTrips)
    {
        foreach (var vehicleTrip in vehicleTrips)
        {
            var vehicleEntity = _dbContext.Vehicles.FirstOrDefault(v => v.Vin == vehicleTrip.Vin);
            if (vehicleEntity == null)
            {
                _logger.LogWarning("Vehicle with VIN {Vin} not found in database, skipping trips.", vehicleTrip.Vin);
                continue;
            }

            foreach (var trip in vehicleTrip.Trips)
            {
                var tripEntity = _dbContext.Trips.FirstOrDefault(t => t.TripId == trip.TripId);
                if (tripEntity == null)
                {
                    tripEntity = _mapper.Map<VehicleTripDataModel, TripEntity>(trip);
                    tripEntity.Vehicle = vehicleEntity;
                    _dbContext.Trips.Add(tripEntity);
                }
                else // possible update of existing trip
                {
                    _logger.LogWarning("Trip with ID {TripId} already exists, check for diffs.", trip.TripId);
                }

                if (tripEntity.FuelPrice == null)
                {
                    this._logger.LogDebug("Fuel price of trip {TripId} is null, setting it.", tripEntity.TripId);
                    tripEntity.FuelPrice = this._appConfig.FuelPrice * tripEntity.FuelAmount;
                }

                if (tripEntity.NumberOfTravellers == 0)
                {
                    this._logger.LogDebug("Number of travellers of trip {TripId} is 0, setting it.", tripEntity.TripId);
                    tripEntity.NumberOfTravellers = this._appConfig.DefaultNumberOfTravellers;
                }
            }
        }

        _dbContext.Updates.Add(new UpdateEntity
        {
            UpdateType = UpdateType.Trip
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateTripsMileage(int currentMileage)
    {
        var allTrips = _dbContext.Trips.OrderBy(t => t.TripEndTimestamp).ToArray();
        for (var i = 0; i < allTrips.Length; i++)
        {
            var trip = allTrips[allTrips.Length - 1 - i];
            trip.OverallMileageKm = currentMileage;
            trip.StartMileageKm = trip.OverallMileageKm - trip.MileageKm;
            currentMileage = trip.StartMileageKm;
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task SyncAllData(DateTime? from = null, DateTime? to = null)
    {
        var vehicleInfos = await this.GetVehicleInfos();
        await this.StoreVehicleInfos(vehicleInfos);
        var vehicleLocations = await this.GetVehicleLocations();
        await this.StoreVehicleLocations(vehicleLocations);
        var trips = await this.GetTrips(from: from, to: to);
        await this.StoreTrips(trips);

        foreach (var vehicleInfo in vehicleInfos)
        {
            if (vehicleInfo.Mileage.MileageKm == null)
            {
                _logger.LogWarning("MileageKm is null for vehicle {VehicleId}, skipping mileage update.", vehicleInfo.Overview.Vin);
                continue;
            }

            await this.UpdateTripsMileage(vehicleInfo.Mileage.MileageKm.Value);
        }
    }
}
