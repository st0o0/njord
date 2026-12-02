using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Forecast;

public enum ForecastApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("temperature_2m")]
    Temperature = 1,
    [JsonStringEnumMemberName("apparent_temperature")]
    ApparentTemperature = 2,
    [JsonStringEnumMemberName("wind_speed_10m")]
    WindSpeed = 3,
    [JsonStringEnumMemberName("precipitation")]
    Precipitation = 4,
    [JsonStringEnumMemberName("precipitation_probability")]
    PrecipitationProbability = 5,
    [JsonStringEnumMemberName("cloud_cover")]
    CloudCover = 6,
    [JsonStringEnumMemberName("pressure_msl")]
    Pressure = 7,
    [JsonStringEnumMemberName("weather_code")]
    WeatherCode = 8,
    [JsonStringEnumMemberName("relative_humidity_2m")]
    Humidity = 9,
    [JsonStringEnumMemberName("dew_point_2m")]
    DewPoint = 10,
    [JsonStringEnumMemberName("uv_index")]
    UvIndex = 11,
    [JsonStringEnumMemberName("wind_gusts_10m")]
    WindGusts = 12,
    [JsonStringEnumMemberName("visibility")]
    Visibility = 13,
    [JsonStringEnumMemberName("cape")]
    Cape = 14,
    [JsonStringEnumMemberName("rain")]
    Rain = 15,
    [JsonStringEnumMemberName("snowfall")]
    Snowfall = 16,
    [JsonStringEnumMemberName("soil_temperature_0_to_10cm")]
    SoilTemperature = 17,
    [JsonStringEnumMemberName("freezing_level_height")]
    FreezingLevelHeight = 18,
    [JsonStringEnumMemberName("is_day")]
    IsDay = 19,
    [JsonStringEnumMemberName("shortwave_radiation")]
    ShortwaveRadiation = 20,
    [JsonStringEnumMemberName("direct_radiation")]
    DirectRadiation = 21,
    [JsonStringEnumMemberName("diffuse_radiation")]
    DiffuseRadiation = 22,
    [JsonStringEnumMemberName("direct_normal_irradiance")]
    DirectNormalIrradiance = 23,
    [JsonStringEnumMemberName("sunshine_duration")]
    SunshineDuration = 24,
    [JsonStringEnumMemberName("wind_direction_10m")]
    WindDirection = 25,
    [JsonStringEnumMemberName("global_tilted_irradiance")]
    GlobalTiltedIrradiance = 26,
    [JsonStringEnumMemberName("snow_depth")]
    SnowDepth = 27,
    [JsonStringEnumMemberName("wet_bulb_temperature_2m")]
    WetBulbTemperature = 28,
    [JsonStringEnumMemberName("snowfall_height")]
    SnowfallHeight = 29,
    [JsonStringEnumMemberName("uv_index_clear_sky")]
    UvIndexClearSky = 30,
    [JsonStringEnumMemberName("showers")]
    Showers = 31,
    [JsonStringEnumMemberName("soil_moisture_0_to_1cm")]
    SoilMoisture0To1Cm = 32,
    [JsonStringEnumMemberName("soil_moisture_1_to_3cm")]
    SoilMoisture1To3Cm = 33,
    [JsonStringEnumMemberName("et0_fao_evapotranspiration")]
    Evapotranspiration = 34,
    [JsonStringEnumMemberName("vapour_pressure_deficit")]
    VapourPressureDeficit = 35,
    [JsonStringEnumMemberName("boundary_layer_height")]
    BoundaryLayerHeight = 36,
    [JsonStringEnumMemberName("cloud_cover_low")]
    CloudCoverLow = 37,
    [JsonStringEnumMemberName("cloud_cover_mid")]
    CloudCoverMid = 38,
    [JsonStringEnumMemberName("cloud_cover_high")]
    CloudCoverHigh = 39,
    [JsonStringEnumMemberName("convective_inhibition")]
    ConvectiveInhibition = 40,
    [JsonStringEnumMemberName("lifted_index")]
    LiftedIndex = 41,
    [JsonStringEnumMemberName("surface_pressure")]
    SurfacePressure = 42,
    [JsonStringEnumMemberName("wind_speed_80m")]
    WindSpeed80M = 43,
    [JsonStringEnumMemberName("wind_direction_80m")]
    WindDirection80M = 44,
    [JsonStringEnumMemberName("wind_speed_120m")]
    WindSpeed120M = 45,
    [JsonStringEnumMemberName("wind_direction_120m")]
    WindDirection120M = 46,
    [JsonStringEnumMemberName("temperature_80m")]
    Temperature80M = 47,
    [JsonStringEnumMemberName("temperature_120m")]
    Temperature120M = 48,
    [JsonStringEnumMemberName("wind_speed_100m")]
    WindSpeed100M = 49,
    [JsonStringEnumMemberName("wind_direction_100m")]
    WindDirection100M = 50,
    [JsonStringEnumMemberName("thunderstorm_probability")]
    ThunderstormProbability = 51,
    [JsonStringEnumMemberName("precipitation_type")]
    PrecipitationType = 52,
    [JsonStringEnumMemberName("surface_temperature")]
    SurfaceTemperature = 53,
    [JsonStringEnumMemberName("snowfall_water_equivalent")]
    SnowfallWaterEquivalent = 54,
}
