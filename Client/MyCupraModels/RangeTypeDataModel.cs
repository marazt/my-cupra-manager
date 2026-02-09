using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Client.MyCupraModels;

[JsonConverter(typeof(StringEnumConverter))]
public enum RangeTypeDataModel
{
    [EnumMember(Value = "adBlueKm")]
    AdBlueKm,

    [EnumMember(Value = "cngKm")]
    CngKm,

    [EnumMember(Value = "dieselKm")]
    DieselKm,

    [EnumMember(Value = "electricKm")]
    ElectricKm,

    [EnumMember(Value = "gasolineRangeKm")]
    GasolineKm,

    [EnumMember(Value = "gasKm")]
    GasKm,

    [EnumMember(Value = "lpgKm")]
    LpgKm,

    [EnumMember(Value = "petrolKm")]
    PetrolKm,

    [EnumMember(Value = "noRangeName")]
    NoRangeName
}
