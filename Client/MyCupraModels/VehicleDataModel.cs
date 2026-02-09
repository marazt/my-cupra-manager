using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleDataModel
{
    [JsonProperty("enrollmentStatus")]
    public string? EnrollmentStatus { get; set; }

    [JsonProperty("preEnrolled")]
    public bool? PreenrolledCar { get; set; }

    [JsonProperty("specifications")]
    public CARGarageSpecsDataModel? Specifications { get; set; }

    [JsonProperty("userRole")]
    public string? UserRole { get; set; }

    [JsonProperty("vehicleNickname")]
    public string VehicleNickname { get; set; }

    [JsonProperty("vin")]
    public string? Vin { get; set; }
}
