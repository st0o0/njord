using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Seasonal;

public enum SeasonalWeeklyApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("temperature_2m_efi")]
    TemperatureEfi = 1,
    [JsonStringEnumMemberName("precipitation_efi")]
    PrecipitationEfi = 2,
    [JsonStringEnumMemberName("temperature_2m_sot10")]
    TemperatureSot10 = 3,
    [JsonStringEnumMemberName("temperature_2m_sot90")]
    TemperatureSot90 = 4,
    [JsonStringEnumMemberName("precipitation_sot90")]
    PrecipitationSot90 = 5,
    [JsonStringEnumMemberName("temperature_2m_anomaly_gt0")]
    TemperatureAnomalyGt0 = 6,
    [JsonStringEnumMemberName("temperature_2m_anomaly_gt1")]
    TemperatureAnomalyGt1 = 7,
    [JsonStringEnumMemberName("temperature_2m_anomaly_gt2")]
    TemperatureAnomalyGt2 = 8,
    [JsonStringEnumMemberName("temperature_2m_anomaly_ltm1")]
    TemperatureAnomalyLtM1 = 9,
    [JsonStringEnumMemberName("temperature_2m_anomaly_ltm2")]
    TemperatureAnomalyLtM2 = 10,
    [JsonStringEnumMemberName("precipitation_anomaly_gt0")]
    PrecipitationAnomalyGt0 = 11,
    [JsonStringEnumMemberName("precipitation_anomaly_gt10")]
    PrecipitationAnomalyGt10 = 12,
    [JsonStringEnumMemberName("precipitation_anomaly_gt20")]
    PrecipitationAnomalyGt20 = 13,
}
