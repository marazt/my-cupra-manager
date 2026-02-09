using Client.MyCupraModels;
using Core.Utils;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Client;

public class MyCupraApiClient : IMyCupraApiClient
{
    private const string BASE_URL = "https://ola.prod.code.seat.cloud.vwgroup.com";
    private const string CONNECTION_ENDPOINT = "/vehicles/{vin}/connection";
    private const string DEPARTURE_TIMES_ENDPOINT = "/v1/vehicles/{vin}/departure-timers"; // Yes, they have typo in url.
    private const string LAST_DRIVING_DATA_TRIP_ENDPOINT = "/v1/vehicles/{vin}/driving-data/{tripType}/last";
    private const string MAINTENANCE_ENDPOINT = "/v1/vehicles/{vin}/maintenance";
    private const string MEASUREMENTS_ENGINES_ENDPOINT = "/v1/vehicles/{vin}/measurements/engines";
    private const string MILEAGE_ENDPOINT = "/v1/vehicles/{vin}/mileage";
    private const string MY_CAR_ENDPOINT = "/v5/users/{userId}/vehicles/{vin}/mycar";
    private const string PERMISSIONS_ENDPOINT = "/v1/vehicles/{vin}/permission";
    private const string RELATION_STATUS_ENDPOINT = "v1/users/{userId}/vehicles/{vin}/relation-status";
    private const string SPECIFICATIONS_ENDPOINT = "/v2/vehicles/{vin}/specifications";
    private const string STATUS_ENDPOINT = "/v2/vehicles/{vin}/status";
    private const string VEHICLE_DRIVING_DATA_ENDPOINT = "/v2/vehicles/{vin}/driving-data/{tripType}"; // WEEKLY, MONTHLY, CUSTOM - 0,1,2
    private const string VEHICLE_RANGES_ENDPOINT = "/v1/vehicles/{vin}/ranges";
    private const string VEHICLES_ENDPOINT = "/v2/users/{userId}/garage/vehicles";
    private const string WARNING_LIGHTS_ENDPOINT = "/v3/vehicles/{vin}/warninglights";
    private const string PARKING_POSITION_ENDPOINT = "/v1/vehicles/{vin}/parkingposition";

    private readonly IOAuthSession _oauthSession;
    private readonly ILogger _logger;

    private readonly string? _vin;

    public MyCupraApiClient(IOAuthSession oauthSession, ILogger<MyCupraApiClient> logger)
    {
        _oauthSession = oauthSession;
        _logger = logger;
    }

    public async Task<CARGarageListDataModel> GetConnection(string vin)
    {
        return await GetAsync<CARGarageListDataModel>(BASE_URL + CONNECTION_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<DepartureTimesGetResponseModel> GetDepartureTimes(string vin)
    {
        return await GetAsync<DepartureTimesGetResponseModel>(BASE_URL + DEPARTURE_TIMES_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<VehicleTripDataModel> GetLastDrivingDataTrip(string vin, IntervalType intervalType)
    {
        return await GetAsync<VehicleTripDataModel>(BASE_URL + LAST_DRIVING_DATA_TRIP_ENDPOINT.Replace("{vin}", vin)
            .Replace("{tripType}", intervalType.ToString().ToUpper()));
    }

    public async Task<CARMaintenanceDataModel> GetMaintenance(string vin)
    {
        return await GetAsync<CARMaintenanceDataModel>(BASE_URL + MAINTENANCE_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<MeasurementEnginesDataModel> GetMeasurementsEngines(string vin)
    {
        return await GetAsync<MeasurementEnginesDataModel>(BASE_URL + MEASUREMENTS_ENGINES_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<CARMileageDataModel> GetMileage(string vin)
    {
        return await GetAsync<CARMileageDataModel>(BASE_URL + MILEAGE_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<MyCarDataModel> GetMyCar(string vin)
    {
        return await GetAsync<MyCarDataModel>(BASE_URL + MY_CAR_ENDPOINT.Replace("{userId}", _oauthSession.UserId ?? "{userId}").Replace("{vin}", vin));
    }

    public async Task<VehiclePermissionsDataModel> GetPermissions(string vin)
    {
        return await GetAsync<VehiclePermissionsDataModel>(BASE_URL + PERMISSIONS_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<RelationStatusDataModel> GetRelationStatus(string vin)
    {
        return await GetAsync<RelationStatusDataModel>(BASE_URL + RELATION_STATUS_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<CARSpecsDataModel> GetSpecifications(string vin)
    {
        return await GetAsync<CARSpecsDataModel>(BASE_URL + SPECIFICATIONS_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<CARStatusDataModel> GetStatus(string vin)
    {
        return await GetAsync<CARStatusDataModel>(BASE_URL + STATUS_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<VehicleTripDataModelContainer> GetVehicleTripDrivingData(string vin, IntervalType intervalType, DateTime from, DateTime? to)
    {
        // https://ola.prod.code.seat.cloud.vwgroup.com/v2/vehicles/VSSZZZKL3SR047450/driving-data/CUSTOM?from=2025-11-30T00:00:00Z&to=2025-12-21T00:00:00Z&distanceUnit=km&speedUnit=kmph

        if (intervalType == IntervalType.Custom && to == null)
        {
            to = DateTime.Now.AddDays(1).StartOfDay();
        }

        var dateFormat = "yyyy-MM-ddTHH:mm:ssZ";
        var dates = $"?from={from.ToString(dateFormat)}";
        if (to != null)
        {
            dates += $"&to={to?.ToString(dateFormat)}";
        }
        dates += "&distanceUnit=km&speedUnit=kmph";

        return await GetAsync<VehicleTripDataModelContainer>(BASE_URL +
                                                             VEHICLE_DRIVING_DATA_ENDPOINT.Replace("{vin}", vin)
                                                                 .Replace("{tripType}", intervalType.ToString().ToUpper()) + dates);
    }

    public async Task<VehicleRangesDataModel> GetVehicleRanges(string vin)
    {
        return await GetAsync<VehicleRangesDataModel>(BASE_URL + VEHICLE_RANGES_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<CARGarageListDataModel> GetVehicles()
    {
        return await GetAsync<CARGarageListDataModel>(BASE_URL + VEHICLES_ENDPOINT.Replace("{userId}", _oauthSession.UserId ?? "{userId}"));
    }

    public async Task<VehicleDataModel> GetVehicle(string vin)
    {
        var vehicles = await GetVehicles();
        return vehicles.Vehicles.FirstOrDefault(v => v.Vin == vin);
    }

    public async Task<WarningsListDataModel> GetWarningLights(string vin)
    {
        return await GetAsync<WarningsListDataModel>(BASE_URL + WARNING_LIGHTS_ENDPOINT.Replace("{vin}", vin));
    }

    public async Task<ParkingPosition> GetParkingPosition(string vin)
    {
        return await GetAsync<ParkingPosition>(BASE_URL + PARKING_POSITION_ENDPOINT.Replace("{vin}", vin));
    }


    private async Task<T> GetAsync<T>(string url)
    {
        await CheckIfLoggedIn();
        url = url.Replace("{userId}", _oauthSession.UserId);

        var httpClient = await _oauthSession.GetHttpClientForRequest();
        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(responseBody);
    }

    private async Task CheckIfLoggedIn()
    {
        if (_oauthSession.UserId == null) await _oauthSession.Login();
        if (_oauthSession.UserId == null) throw new Exception("Failed to login");
    }
}
