using Velopack;
using Win2Pad.App.Services;

namespace Win2Pad.App;

public static class Program
{
    /// <summary>
    /// Velopack runs first: when the installer, an update or the uninstaller starts the app with
    /// one of its hook arguments, it handles it and exits before any window or hook exists.
    /// </summary>
    [STAThread]
    public static void Main(string[] args)
    {
        VelopackApp.Build()
            // A Run value left behind would start a program that no longer exists at every sign-in.
            .OnBeforeUninstallFastCallback(_ => StartupService.Set(false))
            .Run();

        // Portable fork defaults. Explicit environment overrides remain available for testing.
        SetDefault("WIN2PAD_RAW_POINTER", "1");
        SetDefault("WIN2PAD_SCROLL_OVERLAY", "1");
        SetDefault("WIN2PAD_POINTER_START_PACING", "1");
        SetDefault("WIN2PAD_POINTER_INTERVAL_MS", "5");
        SetDefault("WIN2PAD_TOUCHPAD_SCROLL_UNITS", "40");
        SetDefault("WIN2PAD_TOUCH_GESTURES", "1");
        SetDefault("WIN2PAD_PINCH_SHORTCUTS", "1");

        // Before anything reads its settings: bring over those of development builds.
        Win2Pad.Core.AppPaths.MigrateLegacySettings();

        var app = new App();
        app.InitializeComponent();
        app.Run();
    }

    private static void SetDefault(string name, string value)
    {
        if (Environment.GetEnvironmentVariable(name) is null)
            Environment.SetEnvironmentVariable(name, value);
    }
}
