using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class ConnectionStatus
{
    [JsonProperty("mode")]
    [NotNull]
    public string Status { get; private set; }
}
