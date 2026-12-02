using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Flood;

public enum FloodApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("river_discharge")]
    Discharge = 1,
    [JsonStringEnumMemberName("river_discharge_mean")]
    DischargeMean = 2,
    [JsonStringEnumMemberName("river_discharge_median")]
    DischargeMedian = 3,
    [JsonStringEnumMemberName("river_discharge_max")]
    DischargeMax = 4,
    [JsonStringEnumMemberName("river_discharge_min")]
    DischargeMin = 5,
    [JsonStringEnumMemberName("river_discharge_p25")]
    DischargeP25 = 6,
    [JsonStringEnumMemberName("river_discharge_p75")]
    DischargeP75 = 7,
}
