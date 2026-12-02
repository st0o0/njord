namespace Njord.Messages.Results;

public enum LimitingKind
{
    Unknown = 0,
    None = 1,
    Rain = 2,
    Uv = 3,
    Wind = 4,
    TemperatureHigh = 5,
    TemperatureLow = 6,
    Humidity = 7,
    Pollen = 8,
    AirQuality = 9,
    Visibility = 10,
    Thunderstorm = 11,
    Darkness = 12,
}

public sealed record LimitingFactor(LimitingKind Kind, DateTimeOffset From, double Value);

public sealed record ActivityWindow(DateTimeOffset Start, DateTimeOffset End, int Score, LimitingFactor? Limiting);
