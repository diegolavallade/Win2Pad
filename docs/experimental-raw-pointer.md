# Experimental relative pointer input

The default remains the original hook-based motion. Set WIN2PAD_RAW_POINTER=1 before starting Win2Pad to try relative Raw Input while controlling a tablet. The low-level hook still handles local suppression, clicks and wheel messages; its motion is not forwarded in this mode. Raw Input registration failure falls back to legacy motion. A touchpad may not deliver usable relative reports: use the normal switch shortcut or Ctrl+Alt+Q to return to Windows, close Win2Pad and unset the variable.

Set WIN2PAD_INPUT_TIMING=1 to write the existing timing summary on capture shutdown, with added raw/hook move counts, null-device raw count, and maximum raw axis delta. These aggregate diagnostics contain no typed text. Look under %LOCALAPPDATA%\MalvioApps\Win2Pad\logs.

Compare slow target acquisition, fast flicks, stopping abruptly, and a physical mouse if available. Raw counts can feel slower because Windows pointer acceleration is bypassed. Use the existing pointer speed setting if necessary. Switch with a hotkey initially to isolate motion from edge estimation. This experiment does not change BLE coalescing, native touchpad gestures or horizontal scrolling. Hardware validation is pending.

Reference: https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-rawinputheader
