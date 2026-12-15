namespace Win2Pad.Core;

/// <summary>Converts high-resolution Windows wheel deltas to whole HID wheel steps.</summary>
internal sealed class WheelDeltaAccumulator
{
    private const int WheelDelta = 120;
    private readonly object _sync = new();
    private int _remainder;

    public int Add(short delta)
    {
        lock (_sync)
        {
            var total = _remainder + delta;
            var steps = total / WheelDelta;
            _remainder = total % WheelDelta;
            return steps;
        }
    }

    public void Reset()
    {
        lock (_sync) _remainder = 0;
    }
}
