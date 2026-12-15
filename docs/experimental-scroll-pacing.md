# Experimental scroll routing and pacing

Desktop app only: WIN2PAD_SCROLL_OVERLAY=1 displays a nearly transparent input window while remote capture is active. It catches vertical WM_MOUSEWHEEL/WM_POINTERWHEEL events delivered directly to a window, not seen by the global hook. Horizontal messages are consumed but not forwarded because the existing descriptor has no horizontal wheel. The overlay may change Windows focus; Ctrl+Alt+Q is the emergency return. No registry settings are changed.

WIN2PAD_POINTER_START_PACING=1 schedules normal motion relative to notification start, not completion, while awaiting every notification. First compare with the existing negotiated interval. Optionally set WIN2PAD_POINTER_INTERVAL_MS=8 (5–50 ms accepted) to override the negotiated interval only with one selected host and one subscribed link. This can overload BLE: remove the override if there is drift or lag. All flags are off by default. WIN2PAD_INPUT_TIMING=1 writes aggregate pacing and wheel counts to pointer-pacing-*.log on capture stop. Notification timing is not on-air delivery timing.

Hardware validation pending. Native per-contact gestures and horizontal HID reporting are separate changes. The overlay approach is inspired by https://github.com/ManojReddy999/windows-ipad-control/blob/HEAD/src/OverlayForm.cs (independent implementation).
