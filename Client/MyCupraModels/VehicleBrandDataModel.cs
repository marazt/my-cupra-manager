using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum VehicleBrandDataModel
{
    [EnumMember(Value = "CUPRA")]
    Cupra,

    [EnumMember(Value = "SEAT")]
    Seat
}
