using Win2Pad.Core;
using Xunit;

namespace Win2Pad.Core.Tests;

public sealed class TouchpadScrollTests
{
    [Theory]
    [InlineData(40, 3)]
    [InlineData(30, 4)]
    [InlineData(120, 1)]
    public void Window_scroll_granularity(int units, int steps)
    {
        var wheel = new WheelDeltaAccumulator(units);
        int total = 0;
        for (int i = 0; i < 8; i++) total += wheel.Add(15);
        Assert.Equal(steps, total);
    }

    [Theory]
    [InlineData(4, -5)]
    [InlineData(-7, 8)]
    [InlineData(1000, -1000)]
    public void Two_axes_have_independent_signed_bytes(int v, int h)
    {
        var report = HidReports.Mouse(MouseButtons.Left, 100, -200, v, h);
        Assert.Equal(7, report.Length);
        Assert.Equal(Math.Clamp(v, -127, 127), (int)(sbyte)report[5]);
        Assert.Equal(Math.Clamp(h, -127, 127), (int)(sbyte)report[6]);
        Assert.Equal(100, (int)BitConverter.ToInt16(report, 1));
        Assert.Equal(-200, (int)BitConverter.ToInt16(report, 3));
    }

    [Fact]
    public void Queue_preserves_both_axes()
    {
        var queue = new CaptureSession.ReportQueue();
        queue.EnqueueMouse(MouseButtons.None, 3, 4, 2, -3);
        queue.EnqueueMouse(MouseButtons.None, 0, 0, -1, 5);
        Assert.True(queue.TryTakeMouseReport(out var report));
        Assert.Equal((3, 4, 1, 2), (report.Dx, report.Dy, report.Wheel, report.HorizontalWheel));
    }

    [Theory]
    [InlineData("40", 40)]
    [InlineData("15", 15)]
    [InlineData("0", 120)]
    [InlineData("121", 120)]
    [InlineData(null, 120)]
    public void Granularity_is_bounded(string? value, int expected) =>
        Assert.Equal(expected, WheelDeltaAccumulator.WindowUnits(value));
}
