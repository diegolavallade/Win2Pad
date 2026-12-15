using Win2Pad.Core;
using Xunit;

namespace Win2Pad.Core.Tests;

public sealed class PointerTimingTests
{
    [Theory]
    [InlineData("5", 5)]
    [InlineData("8", 8)]
    [InlineData("50", 50)]
    [InlineData("4", null)]
    [InlineData("51", null)]
    [InlineData("bad", null)]
    [InlineData(null, null)]
    public void Override_is_bounded(string? text, int? expected) =>
        Assert.Equal(expected, PointerTiming.ExperimentInterval(text));
}
