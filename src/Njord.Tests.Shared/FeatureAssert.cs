using Njord.Messages.Stream;
using Xunit;

namespace Njord.Tests.Shared;

public static class FeatureAssert
{
    public static void NoResult(PipelineEvent? result)
    {
        Assert.True(result is null,
            $"Expected no result but got {result?.GetType().Name}: {result}");
    }
}
