using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARMaintenanceDataModel
{
    [JsonProperty("inspectionDueDays")]
    public int? InspectionDueDays { get; private set; }

    [JsonProperty("inspectionDueKm")]
    public int? InspectionDueKm { get; private set; }

    [JsonProperty("oilServiceDueDays")]
    public int? OilServiceDueDays { get; private set; }

    [JsonProperty("oilServiceDueKm")]
    public int? OilServiceDueKm { get; private set; }
}
