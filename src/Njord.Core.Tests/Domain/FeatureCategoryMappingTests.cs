using Njord.Core.Domain;

namespace Njord.Core.Tests.Domain;

public sealed class FeatureCategoryMappingTests
{
    public static TheoryData<FeatureCategory> AllCategories()
    {
        var data = new TheoryData<FeatureCategory>();
        foreach (var value in Enum.GetValues<FeatureCategory>().Where(v => v != FeatureCategory.Unknown))
        {
            data.Add(value);
        }

        return data;
    }

    [Theory(Timeout = 5_000)]
    [MemberData(nameof(AllCategories))]
    public void Category_maps_to_non_empty_lowercase_wire_name(FeatureCategory category)
    {
        _ = TestContext.Current.CancellationToken;
        var name = category.ToWireName();
        Assert.False(string.IsNullOrEmpty(name));
        Assert.Equal(name, name.ToLowerInvariant());
    }

    [Fact(Timeout = 5_000)]
    public void All_category_values_are_covered()
    {
        _ = TestContext.Current.CancellationToken;
        foreach (var value in Enum.GetValues<FeatureCategory>().Where(v => v != FeatureCategory.Unknown))
        {
            var ex = Record.Exception(() => value.ToWireName());
            Assert.Null(ex);
        }
    }

    [Fact(Timeout = 5_000)]
    public void The_unknown_category_has_no_wire_name()
    {
        _ = TestContext.Current.CancellationToken;
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => FeatureCategory.Unknown.ToWireName());
        Assert.Equal("category", ex.ParamName);
    }
}
