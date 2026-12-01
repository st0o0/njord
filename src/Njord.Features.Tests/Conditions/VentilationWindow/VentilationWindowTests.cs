using Microsoft.Extensions.Options;
using Njord.Features.Conditions.VentilationWindow;
using Njord.Messages.Results.Conditions;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Conditions.VentilationWindow;

public sealed class VentilationWindowTests
{
    private static Features.Conditions.VentilationWindow.VentilationWindow Feature(VentilationWindowConfig? cfg = null) =>
        new(Options.Create(cfg ?? new VentilationWindowConfig { Enabled = true }));

    [Fact]
    public void The_whole_day_is_advised_when_air_and_weather_stay_good()
    {
        var advice = Assert.IsType<VentilationWindowResult>(Run(Feature(), Now, Combined(Day(), CleanAir())));

        Assert.Multiple(
            () => Assert.Equal(Now, advice.BestStart),
            () => Assert.Equal(Now.AddHours(24), advice.BestEnd));
    }

    [Fact]
    public void The_longest_contiguous_window_is_picked()
    {
        var air = CleanAir(shape: (hour, point) => hour is 3 or 4 ? point with { Pm25 = 40.0 } : point);

        var advice = Assert.IsType<VentilationWindowResult>(Run(Feature(), Now, Combined(Day(), air)));

        Assert.Multiple(
            () => Assert.Equal(Now.AddHours(5), advice.BestStart),
            () => Assert.Equal(Now.AddHours(24), advice.BestEnd));
    }

    [Fact]
    public void Nothing_is_reported_when_the_air_is_polluted()
    {
        var air = CleanAir(shape: (_, point) => point with { Pm25 = 40.0 });

        FeatureAssert.NoResult(Run(Feature(), Now, Combined(Day(), air)));
    }

    [Fact]
    public void Nothing_is_reported_without_air_quality_data() => FeatureAssert.NoResult(Run(Feature(), Now, ForecastOnly(Day())));

    [Fact]
    public void High_pollen_blocks_the_window()
    {
        var air = CleanAir(shape: (_, point) => point with { BirchPollen = 25.0 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(Day(), air)));
    }

    [Fact]
    public void Cold_temperature_blocks_the_window()
    {
        var weather = Uniform(p => p with { Temperature = 10.0 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(weather, CleanAir())));
    }

    [Fact]
    public void Hot_temperature_blocks_the_window()
    {
        var weather = Uniform(p => p with { Temperature = 30.0 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(weather, CleanAir())));
    }

    [Fact]
    public void Rain_blocks_the_window()
    {
        var weather = Uniform(p => p with { Precipitation = 0.5 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(weather, CleanAir())));
    }

    [Fact]
    public void Mugwort_pollen_is_also_considered()
    {
        var air = CleanAir(shape: (_, point) => point with { Mugwort = 25.0 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(Day(), air)));
    }

    [Fact]
    public void Wider_temperature_range_opens_the_window()
    {
        var weather = Uniform(p => p with { Temperature = 30.0 });
        FeatureAssert.NoResult(Run(Feature(), Now, Combined(weather, CleanAir())));

        var custom = Feature(new VentilationWindowConfig { Enabled = true, MaxTemperatureCelsius = 35.0 });
        Assert.IsType<VentilationWindowResult>(Run(custom, Now, Combined(weather, CleanAir())));
    }
}
