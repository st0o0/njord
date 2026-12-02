using System.Text.Json.Serialization;

namespace Njord.OpenMeteo.Marine;

public enum MarineApiVariable
{
    Unknown = 0,
    [JsonStringEnumMemberName("wave_height")]
    WaveHeight = 1,
    [JsonStringEnumMemberName("wave_period")]
    WavePeriod = 2,
    [JsonStringEnumMemberName("wave_direction")]
    WaveDirection = 3,
    [JsonStringEnumMemberName("sea_surface_temperature")]
    WaterTemperature = 4,
    [JsonStringEnumMemberName("wind_wave_height")]
    WindWaveHeight = 5,
    [JsonStringEnumMemberName("wind_wave_period")]
    WindWavePeriod = 6,
    [JsonStringEnumMemberName("wind_wave_direction")]
    WindWaveDirection = 7,
    [JsonStringEnumMemberName("wind_wave_peak_period")]
    WindWavePeakPeriod = 8,
    [JsonStringEnumMemberName("swell_wave_height")]
    SwellWaveHeight = 9,
    [JsonStringEnumMemberName("swell_wave_period")]
    SwellWavePeriod = 10,
    [JsonStringEnumMemberName("swell_wave_direction")]
    SwellWaveDirection = 11,
    [JsonStringEnumMemberName("swell_wave_peak_period")]
    SwellWavePeakPeriod = 12,
    [JsonStringEnumMemberName("sea_level_height_msl")]
    SeaLevelHeight = 13,
    [JsonStringEnumMemberName("ocean_current_velocity")]
    OceanCurrentVelocity = 14,
    [JsonStringEnumMemberName("ocean_current_direction")]
    OceanCurrentDirection = 15,
    [JsonStringEnumMemberName("secondary_swell_wave_height")]
    SecondarySwellWaveHeight = 16,
    [JsonStringEnumMemberName("secondary_swell_wave_direction")]
    SecondarySwellWaveDirection = 17,
    [JsonStringEnumMemberName("secondary_swell_wave_period")]
    SecondarySwellWavePeriod = 18,
    [JsonStringEnumMemberName("tertiary_swell_wave_height")]
    TertiarySwellWaveHeight = 19,
    [JsonStringEnumMemberName("tertiary_swell_wave_direction")]
    TertiarySwellWaveDirection = 20,
    [JsonStringEnumMemberName("tertiary_swell_wave_period")]
    TertiarySwellWavePeriod = 21,
    [JsonStringEnumMemberName("invert_barometer_height")]
    InvertBarometerHeight = 22,
    [JsonStringEnumMemberName("wave_peak_period")]
    WavePeakPeriod = 23,
}
