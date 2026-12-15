namespace Win2Pad.Core;

/// <summary>Converts high-resolution Windows wheel deltas to whole HID wheel steps.</summary>
internal sealed class WheelDeltaAccumulator
{
    private readonly int _unitsPerStep;

    public WheelDeltaAccumulator(int unitsPerStep = 120)
    {
        if (unitsPerStep is < 1 or > 120) throw new ArgumentOutOfRangeException(nameof(unitsPerStep));
        _unitsPerStep = unitsPerStep;
    }

    internal static int WindowUnits(string? value) =>
        int.TryParse(value, out var units) && units is >= 15 and <= 120 ? units : 120;
    private readonly object _sync = new();
    private int _remainder;

    public int Add(short delta)
    {
        lock (_sync)
        {
            var total = _remainder + delta;
            var steps = total / _unitsPerStep;
            _remainder = total % _unitsPerStep;
            return steps;
        }
    }

    public void Reset()
    {
        lock (_sync) _remainder = 0;
    }
}
