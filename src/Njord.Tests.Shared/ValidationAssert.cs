using Microsoft.Extensions.Options;
using Xunit;

namespace Njord.Tests.Shared;

public static class ValidationAssert
{
    public static void Succeeded(ValidateOptionsResult result)
    {
        Assert.True(result.Succeeded,
            result.Failures is not null
                ? $"Expected validation to succeed but it failed: {string.Join("; ", result.Failures)}"
                : "Expected validation to succeed but it failed (no failure messages)");
    }

    public static string SingleFailure(ValidateOptionsResult result)
    {
        Assert.True(result.Failed);
        Assert.NotNull(result.Failures);
        return Assert.Single(result.Failures);
    }
}
