namespace Client.MyCupraModels;

public class VehicleInfo
{
    public VehicleDataModel Overview { get; set; }

    public CARMileageDataModel Mileage { get; set; }

    public CARSpecsDataModel Specifications { get; set; }

    public CARStatusDataModel Status { get; set; }

    public List<VehicleTripDataModel> ShortTrips { get; set; }

    // public List<VehicleTripDataModel> LongTrips { get; set; }

    // public List<VehicleTripDataModel> CyclicTrips { get; set; }

    public VehicleRangesDataModel Ranges { get; set; }

    public WarningsListDataModel WarningLights { get; set; }

    public ParkingPosition ParkingPosition { get; set; }
}
