using Njord.Core.Polling;

namespace Njord.Core.Tests.Polling;

public sealed class DomainDefaultsTests
{
    [Theory]
    [InlineData(DomainKind.Forecast, 60)]
    [InlineData(DomainKind.AirQuality, 60)]
    [InlineData(DomainKind.Marine, 360)]
    [InlineData(DomainKind.Ensemble, 360)]
    [InlineData(DomainKind.Seasonal, 1440)]
    [InlineData(DomainKind.Flood, 1440)]
    public void Every_domain_has_its_default_poll_interval(DomainKind domain, int minutes) =>
        Assert.Equal(TimeSpan.FromMinutes(minutes), DomainDefaults.PollInterval(domain));

    [Fact]
    public void The_unknown_domain_has_no_default_poll_interval()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => DomainDefaults.PollInterval(DomainKind.Unknown));

        Assert.Equal("domain", ex.ParamName);
    }
}
