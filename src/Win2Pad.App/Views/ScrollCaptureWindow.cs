using System.Runtime.InteropServices;
using Forms = System.Windows.Forms;

namespace Win2Pad.App.Views;

/// <summary>
/// Opt-in desktop target for touchpad wheel messages that bypass WH_MOUSE_LL.
/// Only visible while remote input is active. Ordinary hook wheel events are swallowed
/// before they reach this window, so they are not sent a second time.
/// </summary>
internal sealed class ScrollCaptureWindow : Forms.Form
{
    private const int MouseWheel = 0x020A, MouseHWheel = 0x020E;
    private const int PointerWheel = 0x024E, PointerHWheel = 0x024F;
    private readonly Action<short> _wheel;
    private readonly Action _exit;
    private IntPtr _previousForeground;

    public ScrollCaptureWindow(Action<short> wheel, Action exit)
    {
        _wheel = wheel;
        _exit = exit;
        FormBorderStyle = Forms.FormBorderStyle.None;
        StartPosition = Forms.FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = System.Drawing.Color.Black;
        Opacity = 0.02;
        KeyPreview = true;
    }

    public void ShowCapture()
    {
        if (Visible) return;
        _previousForeground = GetForegroundWindow();
        Bounds = Forms.SystemInformation.VirtualScreen;
        Show();
        Activate();
    }

    public void HideCapture()
    {
        if (!Visible) return;
        var restore = GetForegroundWindow() == Handle;
        Hide();
        if (restore && _previousForeground != IntPtr.Zero)
            SetForegroundWindow(_previousForeground);
        _previousForeground = IntPtr.Zero;
    }

    protected override void WndProc(ref Forms.Message m)
    {
        if (m.Msg is MouseWheel or PointerWheel)
        {
            _wheel(unchecked((short)((long)m.WParam >> 16)));
            return;
        }
        // The current HID descriptor has no horizontal wheel. Do not leak it to Windows.
        if (m.Msg is MouseHWheel or PointerHWheel) return;
        base.WndProc(ref m);
    }

    protected override void OnKeyDown(Forms.KeyEventArgs e)
    {
        if (e.Control && e.Alt && e.KeyCode == Forms.Keys.Q)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _exit();
            return;
        }
        base.OnKeyDown(e);
    }

    protected override void OnFormClosing(Forms.FormClosingEventArgs e)
    {
        if (e.CloseReason == Forms.CloseReason.UserClosing)
        {
            e.Cancel = true;
            _exit();
            return;
        }
        base.OnFormClosing(e);
    }

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hwnd);
}
