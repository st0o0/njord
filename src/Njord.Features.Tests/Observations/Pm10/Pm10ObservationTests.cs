using Microsoft.Extensions.Options;
using Njord.Core;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Observations.Pm10;
using Njord.Messages.Results;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.FeatureRunner;

namespace Njord.Features.Tests.Observations.Pm10;

public sealed class Pm10ObservationTests
{
    private static readonly DateTimeOffset _now = new(2026, 7, 11, 12, 0, 0, TimeSpan.Zero);

    private static Pm10Observation Rule() => new(Options.Create(new Pm10ObservationConfig { Enabled = true }));

    private static LocationForecast Build(double? value) => new(
        new Location("Vienna", 48.2, 16.37),
        AirQuality: new DomainForecast<AirQualityPoint>(DomainKind.AirQuality, _now, TimeResolution.Hourly, [new AirQualityPoint(_now, Pm10: value)]));

    [Fact]
    public void Current_value_is_reported()
    {
        var result = Assert.IsType<ObservationResult>(Run(Rule(), _now, Build(25.0)));

        Assert.Equal("Pm10Observation", result.FeatureName);
        Assert.Equal(25.0, result.Value);
    }

    [Fact]
    public void Missing_value_yields_null() => FeatureAssert.NoResult(Run(Rule(), _now, Build(null)));
}
