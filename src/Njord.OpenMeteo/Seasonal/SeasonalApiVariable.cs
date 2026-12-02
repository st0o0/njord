using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Seasonal;

public enum SeasonalApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("temperature_2m_anomaly")]
    TemperatureAnomaly = 1,
    [JsonStringEnumMemberName("precipitation_anomaly")]
    PrecipitationAnomaly = 2,
    [JsonStringEnumMemberName("precipitation_mean")]
    PrecipitationMean = 3,
}
