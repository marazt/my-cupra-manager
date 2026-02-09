using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum IntervalType
{
    [EnumMember(Value = "WEEKLY")]
    Weekly,

    [EnumMember(Value = "MONTHLY")]
    Monthly,

    [EnumMember(Value = "CUSTOM")]
    Custom,
}
