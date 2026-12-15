using Win2Pad.Core;
using Xunit;

namespace Win2Pad.Core.Tests;

public sealed class RawPointerTests
{
    [Theory]
    [InlineData(0, 1, false, true)]
    [InlineData(0, 0, false, false)]
    [InlineData(0, 0, true, true)]
    [InlineData(0, 1, true, true)]
    [InlineData(1, 0, true, false)]
    [InlineData(1, 1, true, false)]
    [InlineData(1, 1, false, false)]
    [InlineData(8, 0, true, true)]
    public void Relative_input_filter(ushort flags, int device, bool remoteRaw, bool expected)
    {
        Assert.Equal(expected, InputCapture.AcceptRelativeRawMouse(flags, new IntPtr(device), remoteRaw));
    }
}
