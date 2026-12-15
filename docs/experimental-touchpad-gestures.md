# Experimental raw touchpad gestures

Use the previously tested 5 ms pointer and 35-unit scroll settings. Set WIN2PAD_TOUCH_GESTURES=1 to register the digitizer touchpad collection. No HID report-map change; no new pairing expected.

Before testing, set Windows Settings > Bluetooth & devices > Touchpad > Three-finger gestures > Swipes to Nothing. This manual change avoids duplicate Windows shortcuts; restore your usual choice after testing. On iPad remap Caps Lock to Globe in Settings > General > Keyboard > Hardware Keyboard > Modifier Keys for app switcher and adjacent-app shortcuts. This changes Caps Lock behavior on this keyboard. Home uses Cmd+H without remapping.

Three fingers: up = Home, up and hold at least 280 ms = app switcher, left/right = next/previous app. These are shortcuts, not native interactive trackpad gestures. WIN2PAD_PINCH_SHORTCUTS=1 optionally maps separation changes to Cmd+= / Cmd+- (only apps that support these shortcuts; not system-wide pinch). Leave off for the first swipe test. No registry changes, no injected Windows input.

Only complete parallel contact frames are interpreted in this initial experiment; hybrid/serial report formats need additional support. Timing diagnostics show counts of complete/partial/unreadable frames, maximum contacts and emitted actions, without storing positions or typed text. Stop capture and check input-timing logs. If the driver exposes no contact data, gesture mapping cannot work on this build. Horizontal mouse wheel is unchanged: iPad apps differ in AC Pan handling.

References: Microsoft Windows Precision Touchpad Collection and https://github.com/ManojReddy999/windows-ipad-control (independent gesture implementation).
