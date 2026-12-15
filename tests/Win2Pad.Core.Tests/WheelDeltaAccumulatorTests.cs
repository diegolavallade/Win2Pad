using Win2Pad.Core;
using Xunit;

namespace Win2Pad.Core.Tests;

public sealed class WheelDeltaAccumulatorTests
{
    [Theory]
    [InlineData(15)]
    [InlineData(30)]
    [InlineData(60)]
    [InlineData(-15)]
    [InlineData(-30)]
    [InlineData(-60)]
    public void Fractional_deltas_are_preserved(short delta)
    {
        var wheel = new WheelDeltaAccumulator();
        var count = 120 / Math.Abs(delta);
        for (var i = 1; i < count; i++) Assert.Equal(0, wheel.Add(delta));
        Assert.Equal(Math.Sign(delta), wheel.Add(delta));
    }

    [Theory]
    [InlineData(120, 1)]
    [InlineData(-120, -1)]
    [InlineData(240, 2)]
    [InlineData(-240, -2)]
    public void Conventional_wheels_are_unchanged(short delta, int expected)
    {
        var wheel = new WheelDeltaAccumulator();
        Assert.Equal(expected, wheel.Add(delta));
    }

    [Fact]
    public void Direction_reversal_cancels_residual_motion()
    {
        var wheel = new WheelDeltaAccumulator();
        Assert.Equal(0, wheel.Add(90));
        Assert.Equal(0, wheel.Add(-90));
        Assert.Equal(-1, wheel.Add(-120));
    }

    [Fact]
    public void Whole_steps_and_residual_are_both_preserved()
    {
        var wheel = new WheelDeltaAccumulator();
        Assert.Equal(2, wheel.Add(270));
        Assert.Equal(1, wheel.Add(90));
        Assert.Equal(-2, wheel.Add(-240));
    }

    [Fact]
    public void Reset_discards_residual_on_target_change()
    {
        var wheel = new WheelDeltaAccumulator();
        Assert.Equal(0, wheel.Add(90));
        wheel.Reset();
        Assert.Equal(0, wheel.Add(30));
        Assert.Equal(1, wheel.Add(90));
    }
}
