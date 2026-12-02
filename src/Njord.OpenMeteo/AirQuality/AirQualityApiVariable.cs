using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.AirQuality;

public enum AirQualityApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("pm2_5")]
    Pm25 = 1,
    [JsonStringEnumMemberName("pm10")]
    Pm10 = 2,
    [JsonStringEnumMemberName("ozone")]
    Ozone = 3,
    [JsonStringEnumMemberName("nitrogen_dioxide")]
    NitrogenDioxide = 4,
    [JsonStringEnumMemberName("european_aqi")]
    EuropeanAqi = 5,
    [JsonStringEnumMemberName("birch_pollen")]
    BirchPollen = 6,
    [JsonStringEnumMemberName("grass_pollen")]
    GrassPollen = 7,
    [JsonStringEnumMemberName("alder_pollen")]
    Alder = 8,
    [JsonStringEnumMemberName("mugwort_pollen")]
    Mugwort = 9,
    [JsonStringEnumMemberName("carbon_monoxide")]
    CarbonMonoxide = 10,
    [JsonStringEnumMemberName("sulphur_dioxide")]
    SulphurDioxide = 11,
    [JsonStringEnumMemberName("dust")]
    Dust = 12,
    [JsonStringEnumMemberName("ammonia")]
    Ammonia = 13,
    [JsonStringEnumMemberName("olive_pollen")]
    OlivePollen = 14,
    [JsonStringEnumMemberName("us_aqi")]
    UsAqi = 15,
    [JsonStringEnumMemberName("uv_index")]
    UvIndex = 16,
    [JsonStringEnumMemberName("uv_index_clear_sky")]
    UvIndexClearSky = 17,
    [JsonStringEnumMemberName("ragweed_pollen")]
    RagweedPollen = 18,
    [JsonStringEnumMemberName("european_aqi_pm2_5")]
    EuropeanAqiPm25 = 19,
    [JsonStringEnumMemberName("european_aqi_pm10")]
    EuropeanAqiPm10 = 20,
    [JsonStringEnumMemberName("european_aqi_nitrogen_dioxide")]
    EuropeanAqiNitrogenDioxide = 21,
    [JsonStringEnumMemberName("european_aqi_ozone")]
    EuropeanAqiOzone = 22,
    [JsonStringEnumMemberName("european_aqi_sulphur_dioxide")]
    EuropeanAqiSulphurDioxide = 23,
    [JsonStringEnumMemberName("aerosol_optical_depth")]
    AerosolOpticalDepth = 24,
    [JsonStringEnumMemberName("carbon_dioxide")]
    CarbonDioxide = 25,
    [JsonStringEnumMemberName("methane")]
    Methane = 26,
    [JsonStringEnumMemberName("us_aqi_pm2_5")]
    UsAqiPm25 = 27,
    [JsonStringEnumMemberName("us_aqi_pm10")]
    UsAqiPm10 = 28,
    [JsonStringEnumMemberName("us_aqi_nitrogen_dioxide")]
    UsAqiNitrogenDioxide = 29,
    [JsonStringEnumMemberName("us_aqi_ozone")]
    UsAqiOzone = 30,
    [JsonStringEnumMemberName("us_aqi_sulphur_dioxide")]
    UsAqiSulphurDioxide = 31,
    [JsonStringEnumMemberName("us_aqi_carbon_monoxide")]
    UsAqiCarbonMonoxide = 32,
}
