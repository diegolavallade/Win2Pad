# Win2Pad Touchpad Preview — Windows x64

Extract the entire ZIP to a permanent folder, close any running Win2Pad instance, and double-click Win2Pad.exe. The self-contained build includes the .NET runtime. Do not run directly inside the ZIP.

Defaults: relative raw pointer, scroll overlay, start-to-start pacing, 5 ms pointer interval (single selected host only), 40-unit touchpad scroll, horizontal AC Pan, experimental three-finger and pinch shortcuts. No environment variables needed. Timing logs remain optional.

The raw gesture and pinch paths remain experimental and may not work on all touchpads. To avoid duplicate three-finger actions, manually set Windows three-finger swipes to Nothing while testing; restore your normal setting if desired. For app-switcher and adjacent-app shortcuts, Caps Lock must be mapped to Globe on iPadOS. The basic pointer and scrolling do not need those changes. Horizontal scrolling depends on app support. No native trackpad emulation is included.

This build uses the same seven-byte HID descriptor as the two-axis experiment. If upgrading from the original six-byte version, forget the Bluetooth device on the iPad and pair again. If already paired to the two-axis build, a new pairing should not be necessary.

Emergency return: Ctrl+Alt+Q. Existing Win2Pad settings are retained. Portable means no installer; app settings are still stored in LocalAppData. Unsigned preview, no upstream changes; automatic installed-app updates are not used. MIT license and original attribution retained.
