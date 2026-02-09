using AutoMapper;
using Client.MyCupraModels;
using Core.Entities;
using Management.Dtos;

namespace Management.Services;

public class ProfileConfigurations : Profile
{
    public ProfileConfigurations()
    {
        MapVehicleEntityAndVehicleDto();
        MapUpdateEntityAndUpdateDto();
        MapTripEntityAndTripDto();
        MapVehicleInfoAndVehicleEntity();
        MapVehicleInfoAndLocationEntity();
        MapVehicleTripDataModelAndTripEntity();
        MapParkingPositionAndLocationEntity();
        MapLocationEntityAndLocationDto();
        MapServiceActionEntityAndServiceActionDto();
    }

    private void MapVehicleEntityAndVehicleDto()
    {
        CreateMap<VehicleEntity, VehicleDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Vin, opt => opt.MapFrom(src => src.Vin))
            .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Nickname))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        CreateMap<VehicleDto, VehicleEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Vin, opt => opt.MapFrom(src => src.Vin))
            .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Nickname))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
    }

    private void MapVehicleInfoAndVehicleEntity()
    {
        CreateMap<VehicleInfo, VehicleEntity>()
            .ForMember(dest => dest.Vin, opt => opt.MapFrom(src => src.Overview.Vin))
            .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Overview.VehicleNickname));
    }

    private void MapVehicleInfoAndLocationEntity()
    {
        CreateMap<VehicleInfo, LocationEntity>()
            .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.ParkingPosition.Longitude))
            .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.ParkingPosition.Latitude));
    }

    private void MapVehicleTripDataModelAndTripEntity()
    {
        CreateMap<VehicleTripDataModel, TripEntity>()
            .ForMember(dest => dest.TripId, opt => opt.MapFrom(src => src.TripId))
            .ForMember(dest => dest.AverageAuxConsumption, opt => opt.MapFrom(src => src.AverageAuxConsumption))
            .ForMember(dest => dest.AverageElectricConsumption, opt => opt.MapFrom(src => src.AverageElectricConsumption))
            .ForMember(dest => dest.AverageFuelConsumption, opt => opt.MapFrom(src => src.AverageFuelConsumption))
            .ForMember(dest => dest.AverageGasConsumption, opt => opt.MapFrom(src => src.AverageGasConsumption))
            .ForMember(dest => dest.AverageRecuperation, opt => opt.MapFrom(src => src.AverageRecuperation))
            .ForMember(dest => dest.AverageSpeedKmph, opt => opt.MapFrom(src => src.AverageSpeedKmph))
            .ForMember(dest => dest.MileageKm, opt => opt.MapFrom(src => src.MileageKm))
            .ForMember(dest => dest.OverallMileageKm, opt => opt.MapFrom(src => src.OverallMileageKm))
            .ForMember(dest => dest.StartMileageKm, opt => opt.MapFrom(src => src.StartMileageKm))
            .ForMember(dest => dest.TravelTimeMinutes, opt => opt.MapFrom(src => src.TravelTimeMinutes))
            .ForMember(dest => dest.TripEndTimestamp, opt => opt.MapFrom(src => src.TripEndTimestamp))
            .ForMember(dest => dest.ApproximateTripStartTimestamp, opt => opt.MapFrom(src => src.TripEndTimestamp.AddMinutes(-src.TravelTimeMinutes)))
            .ForMember(dest => dest.TripType, opt => opt.MapFrom(src => src.TripType))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ForMember(dest => dest.Description, opt => opt.AllowNull())
            .ForMember(dest => dest.FuelAmount, opt => opt.MapFrom(src => src.AverageFuelConsumption / 100 * src.MileageKm))
            .ForMember(dest => dest.FuelPrice, opt => opt.AllowNull())
            .ForMember(dest => dest.NumberOfTravellers, opt => opt.MapFrom(src => 1));
    }

    private void MapParkingPositionAndLocationEntity()
    {
        CreateMap<ParkingPosition, LocationEntity>()
            .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Longitude))
            .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Latitude));
    }

    private void MapUpdateEntityAndUpdateDto()
    {
        CreateMap<UpdateEntity, UpdateDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UpdateType, opt => opt.MapFrom(src => src.UpdateType))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        CreateMap<UpdateDto, UpdateEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UpdateType, opt => opt.MapFrom(src => src.UpdateType))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
    }

    private void MapLocationEntityAndLocationDto()
    {
        CreateMap<LocationEntity, LocationDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => src.Vehicle.Id))
            .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Longitude))
            .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Latitude))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
    }

    private void MapTripEntityAndTripDto()
    {
        CreateMap<TripEntity, TripDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TripId, opt => opt.MapFrom(src => src.TripId))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.FuelAmount, opt => opt.MapFrom(src => src.FuelAmount))
            .ForMember(dest => dest.FuelPrice, opt => opt.MapFrom(src => src.FuelPrice))
            .ForMember(dest => dest.NumberOfTravellers, opt => opt.MapFrom(src => src.NumberOfTravellers))
            .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => src.Vehicle.Id))
            .ForMember(dest => dest.TripGroupId, opt => opt.MapFrom(src => src.TripGroup != null ? src.TripGroup.Id : Guid.Empty))
            .ForMember(dest => dest.AverageAuxConsumption, opt => opt.MapFrom(src => src.AverageAuxConsumption))
            .ForMember(dest => dest.AverageElectricConsumption, opt => opt.MapFrom(src => src.AverageElectricConsumption))
            .ForMember(dest => dest.AverageFuelConsumption, opt => opt.MapFrom(src => src.AverageFuelConsumption))
            .ForMember(dest => dest.AverageGasConsumption, opt => opt.MapFrom(src => src.AverageGasConsumption))
            .ForMember(dest => dest.AverageRecuperation, opt => opt.MapFrom(src => src.AverageRecuperation))
            .ForMember(dest => dest.AverageSpeedKmph, opt => opt.MapFrom(src => src.AverageSpeedKmph))
            .ForMember(dest => dest.MileageKm, opt => opt.MapFrom(src => src.MileageKm))
            .ForMember(dest => dest.OverallMileageKm, opt => opt.MapFrom(src => src.OverallMileageKm))
            .ForMember(dest => dest.StartMileageKm, opt => opt.MapFrom(src => src.StartMileageKm))
            .ForMember(dest => dest.TravelTimeMinutes, opt => opt.MapFrom(src => src.TravelTimeMinutes))
            .ForMember(dest => dest.TripEndTimestamp, opt => opt.MapFrom(src => src.TripEndTimestamp))
            .ForMember(dest => dest.ApproximateTripStartTimestamp, opt => opt.MapFrom(src => src.ApproximateTripStartTimestamp))
            .ForMember(dest => dest.TripType, opt => opt.MapFrom(src => src.TripType))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        CreateMap<TripDto, TripEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TripId, opt => opt.MapFrom(src => src.TripId))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.FuelAmount, opt => opt.MapFrom(src => src.FuelAmount))
            .ForMember(dest => dest.FuelPrice, opt => opt.MapFrom(src => src.FuelPrice))
            .ForMember(dest => dest.NumberOfTravellers, opt => opt.MapFrom(src => src.NumberOfTravellers))
            .ForMember(dest => dest.AverageAuxConsumption, opt => opt.MapFrom(src => src.AverageAuxConsumption))
            .ForMember(dest => dest.AverageElectricConsumption, opt => opt.MapFrom(src => src.AverageElectricConsumption))
            .ForMember(dest => dest.AverageFuelConsumption, opt => opt.MapFrom(src => src.AverageFuelConsumption))
            .ForMember(dest => dest.AverageGasConsumption, opt => opt.MapFrom(src => src.AverageGasConsumption))
            .ForMember(dest => dest.AverageRecuperation, opt => opt.MapFrom(src => src.AverageRecuperation))
            .ForMember(dest => dest.AverageSpeedKmph, opt => opt.MapFrom(src => src.AverageSpeedKmph))
            .ForMember(dest => dest.MileageKm, opt => opt.MapFrom(src => src.MileageKm))
            .ForMember(dest => dest.OverallMileageKm, opt => opt.MapFrom(src => src.OverallMileageKm))
            .ForMember(dest => dest.StartMileageKm, opt => opt.MapFrom(src => src.StartMileageKm))
            .ForMember(dest => dest.TravelTimeMinutes, opt => opt.MapFrom(src => src.TravelTimeMinutes))
            .ForMember(dest => dest.TripEndTimestamp, opt => opt.MapFrom(src => src.TripEndTimestamp))
            .ForMember(dest => dest.ApproximateTripStartTimestamp, opt => opt.MapFrom(src => src.ApproximateTripStartTimestamp))
            .ForMember(dest => dest.TripType, opt => opt.MapFrom(src => src.TripType))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
    }

    private void MapServiceActionEntityAndServiceActionDto()
    {
        CreateMap<ServiceActionEntity, ServiceActionDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => src.VehicleId))
            .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
            .ForMember(dest => dest.ActionType, opt => opt.MapFrom(src => src.ActionType))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        CreateMap<ServiceActionDto, ServiceActionEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => src.VehicleId))
            .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date ?? DateTime.UtcNow))
            .ForMember(dest => dest.ActionType, opt => opt.MapFrom(src => src.ActionType))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
    }
}
