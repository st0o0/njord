using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Ensemble;

public enum EnsembleApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("temperature_2m_spread")]
    TemperatureSpread = 1,
    [JsonStringEnumMemberName("precipitation_spread")]
    PrecipitationSpread = 2,
    [JsonStringEnumMemberName("wind_speed_10m_spread")]
    WindSpeedSpread = 3,
    [JsonStringEnumMemberName("pressure_msl_spread")]
    PressureMslSpread = 4,
    [JsonStringEnumMemberName("cloud_cover_spread")]
    CloudCoverSpread = 5,
    [JsonStringEnumMemberName("wind_gusts_10m_spread")]
    WindGustsSpread = 6,
    [JsonStringEnumMemberName("cape_spread")]
    CapeSpread = 7,
    [JsonStringEnumMemberName("snowfall_spread")]
    SnowfallSpread = 8,
    [JsonStringEnumMemberName("rain_spread")]
    RainSpread = 9,
    [JsonStringEnumMemberName("dew_point_2m_spread")]
    DewPointSpread = 10,
    [JsonStringEnumMemberName("relative_humidity_2m_spread")]
    HumiditySpread = 11,
    [JsonStringEnumMemberName("surface_pressure_spread")]
    SurfacePressureSpread = 12,
    [JsonStringEnumMemberName("wind_direction_10m_spread")]
    WindDirectionSpread = 13,
    [JsonStringEnumMemberName("wet_bulb_temperature_2m_spread")]
    WetBulbTemperatureSpread = 14,
    [JsonStringEnumMemberName("wind_speed_100m_spread")]
    WindSpeed100MSpread = 15,
}
