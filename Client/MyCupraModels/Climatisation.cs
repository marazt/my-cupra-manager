using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Climatisation
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("climatisationTrigger")]
    public string ClimatisationTrigger { get; set; }

    [JsonProperty("progressBarPct")]
    public double? ProgressBarPct { get; set; }

    [JsonProperty("remainingTime")]
    public int? RemainingTime { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("targetTemperatureCelsius")]
    public double? TargetTemperatureCelsius { get; set; }

    [JsonProperty("targetTemperatureFahrenheit")]
    public double? TargetTemperatureFahrenheit { get; set; }
}
