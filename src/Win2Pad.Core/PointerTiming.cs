namespace Win2Pad.Core;

/// <summary>Aggregate notification scheduling metrics; no key or position history.</summary>
internal sealed class PointerTiming
{
    private long _count, _totalNotify, _maxNotify, _continuousGaps, _totalGap, _maxGap, _maxDelta;
    private long _previous = -1;
    private int _minRequested = int.MaxValue, _maxRequested;

    public static int? ExperimentInterval(string? value) =>
        int.TryParse(value, out var interval) && interval is >= 5 and <= 50 ? interval : null;

    public void Record(long start, long finish, int dx, int dy, int requested)
    {
        var notify = Math.Max(0, finish - start);
        _count++;
        _totalNotify += notify;
        _maxNotify = Math.Max(_maxNotify, notify);
        _minRequested = Math.Min(_minRequested, requested);
        _maxRequested = Math.Max(_maxRequested, requested);
        _maxDelta = Math.Max(_maxDelta, Math.Max(Math.Abs((long)dx), Math.Abs((long)dy)));
        var gap = start - _previous;
        if (_previous >= 0 && gap is >= 0 and <= 100)
        {
            _continuousGaps++;
            _totalGap += gap;
            _maxGap = Math.Max(_maxGap, gap);
        }
        _previous = start;
    }

    public override string ToString() =>
        $"reports={_count}; requested={(_count == 0 ? 0 : _minRequested)}-{_maxRequested} ms; " +
        $"notify avg={(_count == 0 ? 0 : (double)_totalNotify / _count):F1} max={_maxNotify} ms; " +
        $"active gap samples={_continuousGaps} avg={(_continuousGaps == 0 ? 0 : (double)_totalGap / _continuousGaps):F1} max={_maxGap} ms; max axis delta={_maxDelta}";
}
