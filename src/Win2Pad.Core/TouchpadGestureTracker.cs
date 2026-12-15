namespace Win2Pad.Core;

internal readonly record struct TouchContact(int Id, double X, double Y);
internal enum TouchGesture { None, Home, AppSwitcher, NextApp, PreviousApp, ZoomIn, ZoomOut }

/// <summary>Recognizes normalized contact frames. Shortcuts are discrete, not native iPad gestures.</summary>
internal sealed class TouchpadGestureTracker
{
    private int _mode;
    private bool _blocked;
    private double _startX, _startY, _lastX, _lastY, _span;
    private long _lastMove;
    private int[] _ids = [];

    public void Reset() { _mode = 0; _blocked = false; _ids = []; }

    public TouchGesture Feed(TouchContact[] contacts, long now, bool pinch)
    {
        if (contacts.Length == 0)
        {
            var action = _mode == 3 && !_blocked ? Swipe(now) : TouchGesture.None;
            Reset();
            return action;
        }
        if (_blocked) return TouchGesture.None;
        var n = contacts.Length;
        var x = contacts.Average(c => c.X);
        var y = contacts.Average(c => c.Y);
        var ids = contacts.Select(c => c.Id).Order().ToArray();
        if (_mode == 0 || (_mode == 2 && n == 3))
        {
            if (n != 3 && (n != 2 || !pinch)) return TouchGesture.None;
            _mode = n; _ids = ids;
            _startX = _lastX = x; _startY = _lastY = y; _lastMove = now;
            _span = n == 2 ? Span(contacts) : 0;
            return TouchGesture.None;
        }
        if (n < _mode)
        {
            var action = _mode == 3 ? Swipe(now) : TouchGesture.None;
            _blocked = true;
            return action;
        }
        if (n != _mode || !ids.SequenceEqual(_ids)) { _blocked = true; return TouchGesture.None; }
        if (_mode == 3)
        {
            if (Math.Abs(x - _lastX) > .012 || Math.Abs(y - _lastY) > .012)
            { _lastMove = now; _lastX = x; _lastY = y; }
            return TouchGesture.None;
        }
        var distance = Span(contacts);
        // Ignore translation-only scrolls and tiny separations. Emit one step per ~18% scale change.
        if (_span < .025 || distance < .025) { _span = distance; return TouchGesture.None; }
        if (Math.Abs(x - _startX) + Math.Abs(y - _startY) > .15) { _blocked = true; return TouchGesture.None; }
        if (distance >= _span * 1.18) { _span = distance; return TouchGesture.ZoomIn; }
        if (distance <= _span / 1.18) { _span = distance; return TouchGesture.ZoomOut; }
        return TouchGesture.None;
    }

    private TouchGesture Swipe(long now)
    {
        var dx = _lastX - _startX;
        var dy = _lastY - _startY;
        if (Math.Abs(dy) > Math.Abs(dx) * 1.3 && dy < -.10)
            return now - _lastMove >= 280 ? TouchGesture.AppSwitcher : TouchGesture.Home;
        if (Math.Abs(dx) > Math.Abs(dy) * 1.3 && Math.Abs(dx) > .10)
            return dx < 0 ? TouchGesture.NextApp : TouchGesture.PreviousApp;
        return TouchGesture.None;
    }

    private static double Span(TouchContact[] c) =>
        Math.Sqrt(Math.Pow(c[0].X - c[1].X, 2) + Math.Pow(c[0].Y - c[1].Y, 2));

    internal static (KeyModifiers Modifiers, byte[] Keys) Shortcut(TouchGesture action) => action switch
    {
        TouchGesture.Home => (KeyModifiers.LeftGui, [0x0B]), // Cmd+H
        TouchGesture.AppSwitcher => (KeyModifiers.None, [0x39, 0x52]), // Caps (remapped to Globe)+Up
        TouchGesture.NextApp => (KeyModifiers.None, [0x39, 0x4F]),
        TouchGesture.PreviousApp => (KeyModifiers.None, [0x39, 0x50]),
        TouchGesture.ZoomIn => (KeyModifiers.LeftGui, [0x2E]), // Cmd+=; application dependent
        TouchGesture.ZoomOut => (KeyModifiers.LeftGui, [0x2D]),
        _ => (KeyModifiers.None, [])
    };
}
