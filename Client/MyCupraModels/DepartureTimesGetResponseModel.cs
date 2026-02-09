using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class DepartureTimesGetResponseModel
{
    [JsonProperty("minSocPercentage")]
    public int MinSocPercentage { get; private set; }

    [JsonProperty("timers")]
    [NotNull]
    public List<DepartureTimesDataModel> Timers { get; private set; }
}
