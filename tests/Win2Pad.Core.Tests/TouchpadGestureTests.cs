using Win2Pad.Core;
using Xunit;

namespace Win2Pad.Core.Tests;

public sealed class TouchpadGestureTests
{
    private static TouchContact[] Three(double x, double y) =>
        [new(1,x,y), new(2,x+.1,y), new(3,x+.2,y)];
    private static TouchContact[] Two(double span, double y=.5) =>
        [new(1,.5-span/2,y), new(2,.5+span/2,y)];

    [Theory]
    [InlineData(100, 1)]
    [InlineData(500, 2)]
    public void Three_finger_up_distinguishes_hold(int end, int expected)
    {
        var t = new TouchpadGestureTracker();
        Assert.Equal(TouchGesture.None, t.Feed(Three(.2,.6),0,false));
        Assert.Equal(TouchGesture.None, t.Feed(Three(.2,.3),50,false));
        Assert.Equal((TouchGesture)expected, t.Feed([],end,false));
    }

    [Fact]
    public void Pinch_does_not_trigger_on_translation()
    {
        var t = new TouchpadGestureTracker();
        t.Feed(Two(.2),0,true);
        Assert.Equal(TouchGesture.None,t.Feed(Two(.2,.55),20,true));
        Assert.Equal(TouchGesture.ZoomIn,t.Feed(Two(.25,.55),40,true));
        Assert.Equal(TouchGesture.ZoomOut,t.Feed(Two(.19,.55),60,true));
    }

    [Fact]
    public void Horizontal_swipe_emits_only_once()
    {
        var t = new TouchpadGestureTracker();
        t.Feed(Three(.5,.5),0,false);
        t.Feed(Three(.2,.5),50,false);
        Assert.Equal(TouchGesture.NextApp,t.Feed(Two(.2),80,false));
        Assert.Equal(TouchGesture.None,t.Feed([],90,false));
    }

    [Fact]
    public void Four_fingers_cancel_a_three_finger_gesture()
    {
        var t = new TouchpadGestureTracker();
        t.Feed(Three(.2,.6),0,false);
        t.Feed(Three(.2,.3),50,false);
        t.Feed([..Three(.2,.3),new(4,.6,.3)],60,false);
        Assert.Equal(TouchGesture.None,t.Feed([],100,false));
    }
}
