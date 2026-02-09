using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Charging
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("batteryCardStatus")]
    public string BatteryCardStatus { get; set; }

    [JsonProperty("chargeMode")]
    public string ChargeMode { get; set; }

    [JsonProperty("chargeSettings")]
    public string ChargeSettings { get; set; }

    [JsonProperty("currentPct")]
    public int? CurrentPct { get; set; }

    [JsonProperty("preferredChargeMode")]
    public string PreferredChargeMode { get; set; }

    [JsonProperty("progressBarPct")]
    public double? ProgressBarPct { get; set; }

    [JsonProperty("remainingTime")]
    public int? RemainingTime { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("targetPct")]
    public int? TargetPct { get; set; }
}
