using Microsoft.Extensions.Options;
using Njord.Core;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Observations.CarbonMonoxide;
using Njord.Messages.Results;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.FeatureRunner;

namespace Njord.Features.Tests.Observations.CarbonMonoxide;

public sealed class CarbonMonoxideObservationTests
{
    private static readonly DateTimeOffset _now = new(2026, 7, 11, 12, 0, 0, TimeSpan.Zero);

    private static CarbonMonoxideObservation Rule() => new(Options.Create(new CarbonMonoxideObservationConfig { Enabled = true }));

    private static LocationForecast Build(double? value) => new(
        new Location("Vienna", 48.2, 16.37),
        AirQuality: new DomainForecast<AirQualityPoint>(DomainKind.AirQuality, _now, TimeResolution.Hourly, [new AirQualityPoint(_now, CarbonMonoxide: value)]));

    [Fact]
    public void Current_value_is_reported()
    {
        var result = Assert.IsType<ObservationResult>(Run(Rule(), _now, Build(500.0)));

        Assert.Equal("CarbonMonoxideObservation", result.FeatureName);
        Assert.Equal(500.0, result.Value);
    }

    [Fact]
    public void Missing_value_yields_null() => FeatureAssert.NoResult(Run(Rule(), _now, Build(null)));
}
