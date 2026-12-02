namespace Njord.Core.Tests;

public sealed class DomainKindWireMappingTests
{
    public static TheoryData<DomainKind> AllDomains()
    {
        var data = new TheoryData<DomainKind>();
        foreach (var value in Enum.GetValues<DomainKind>().Where(v => v != DomainKind.Unknown))
        {
            data.Add(value);
        }

        return data;
    }

    [Theory(Timeout = 5_000)]
    [MemberData(nameof(AllDomains))]
    public void Domain_maps_to_non_empty_lowercase_wire_name(DomainKind domain)
    {
        _ = TestContext.Current.CancellationToken;
        var name = domain.ToWireName();
        Assert.False(string.IsNullOrEmpty(name));
        Assert.Equal(name, name.ToLowerInvariant());
    }

    [Fact(Timeout = 5_000)]
    public void All_domain_values_are_covered()
    {
        _ = TestContext.Current.CancellationToken;
        foreach (var value in Enum.GetValues<DomainKind>().Where(v => v != DomainKind.Unknown))
        {
            var ex = Record.Exception(() => value.ToWireName());
            Assert.Null(ex);
        }
    }

    [Fact(Timeout = 5_000)]
    public void The_unknown_domain_has_no_wire_name()
    {
        _ = TestContext.Current.CancellationToken;
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => DomainKind.Unknown.ToWireName());
        Assert.Equal("domain", ex.ParamName);
    }
}
