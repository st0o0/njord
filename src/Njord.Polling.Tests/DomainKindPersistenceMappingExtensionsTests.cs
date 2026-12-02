using Njord.Core;
using Njord.Persistence.Events.Polling;

namespace Njord.Polling.Tests;

public sealed class DomainKindPersistenceMappingExtensionsTests
{
    public static TheoryData<DomainKind, PersistedDomainKind> Pairs() => new()
    {
        { DomainKind.Forecast, PersistedDomainKind.Forecast },
        { DomainKind.AirQuality, PersistedDomainKind.AirQuality },
        { DomainKind.Flood, PersistedDomainKind.Flood },
        { DomainKind.Marine, PersistedDomainKind.Marine },
        { DomainKind.Seasonal, PersistedDomainKind.Seasonal },
        { DomainKind.Ensemble, PersistedDomainKind.Ensemble },
    };

    [Theory]
    [MemberData(nameof(Pairs))]
    public void ToPersistence_maps_each_domain_kind(DomainKind domain, PersistedDomainKind expected) =>
        Assert.Equal(expected, domain.ToPersistence());

    [Theory]
    [MemberData(nameof(Pairs))]
    public void ToDomain_maps_each_persisted_domain_kind(DomainKind expected, PersistedDomainKind persisted) =>
        Assert.Equal(expected, persisted.ToDomain());

    [Fact]
    public void Every_domain_kind_has_a_persisted_counterpart_and_back()
    {
        var domains = Enum.GetValues<DomainKind>().Where(v => v != DomainKind.Unknown).ToArray();

        Assert.Multiple(
            () => Assert.Equal(domains.Length, Pairs().Count),
            () => Assert.All(domains, d => Assert.Equal(d, d.ToPersistence().ToDomain())),
            () => Assert.Equal(Enum.GetValues<PersistedDomainKind>().Length - 1, domains.Length));
    }

    [Fact]
    public void ToPersistence_throws_for_an_unknown_domain_kind()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => ((DomainKind)99).ToPersistence());

        Assert.Equal("domain", ex.ParamName);
    }

    [Fact]
    public void ToPersistence_throws_for_the_unknown_domain_kind()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => DomainKind.Unknown.ToPersistence());

        Assert.Equal("domain", ex.ParamName);
    }

    [Theory]
    [InlineData(PersistedDomainKind.Unknown)]
    [InlineData((PersistedDomainKind)99)]
    public void ToDomain_throws_for_an_unknown_or_undefined_persisted_domain_kind(PersistedDomainKind stored)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => stored.ToDomain());

        Assert.Equal("domain", ex.ParamName);
    }

    [Fact]
    public void Intervals_are_persisted_as_domain_entries_under_the_new_numbers()
    {
        var intervals = new Dictionary<DomainKind, TimeSpan>
        {
            [DomainKind.Forecast] = TimeSpan.FromMinutes(60),
            [DomainKind.Seasonal] = TimeSpan.FromHours(24),
            [DomainKind.Ensemble] = TimeSpan.FromMinutes(30),
        };

        Assert.Equal(
            [
                new PersistedDomainInterval(PersistedDomainKind.Forecast, TimeSpan.FromMinutes(60)),
                new PersistedDomainInterval(PersistedDomainKind.Seasonal, TimeSpan.FromHours(24)),
                new PersistedDomainInterval(PersistedDomainKind.Ensemble, TimeSpan.FromMinutes(30)),
            ],
            intervals.ToPersistence());
    }

    [Fact]
    public void Intervals_are_recovered_from_the_domain_entries()
    {
        PersistedDomainInterval[] stored =
        [
            new(PersistedDomainKind.AirQuality, TimeSpan.FromMinutes(45)),
            new(PersistedDomainKind.Marine, TimeSpan.FromHours(3)),
        ];

        Assert.Equal(
            new Dictionary<DomainKind, TimeSpan>
            {
                [DomainKind.AirQuality] = TimeSpan.FromMinutes(45),
                [DomainKind.Marine] = TimeSpan.FromHours(3),
            },
            stored.ToDomain());
    }

    [Fact]
    public void An_interval_for_an_unknown_stored_domain_throws()
    {
        PersistedDomainInterval[] stored = [new(PersistedDomainKind.Unknown, TimeSpan.FromMinutes(45))];

        Assert.Throws<ArgumentOutOfRangeException>(() => stored.ToDomain());
    }
}
