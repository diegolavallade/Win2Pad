# Two-axis scroll experiment

The mouse descriptor now includes Consumer AC Pan and the report is seven bytes instead of six. Forget the Win2Pad Bluetooth device on the iPad and pair again before testing; Windows may also need its bond removed. Re-pair again if rolling back to a six-byte build. No other report formats changed.

Use the working raw pointer, overlay, start pacing and 5 ms override from the preceding experiment. Set WIN2PAD_TOUCHPAD_SCROLL_UNITS=40 to send a wheel step per 40 Windows units received by the overlay (default 120; range 15–120). This increases scroll gain as well as reducing the quantization threshold; compare 60 and 120 if too fast. Physical mouse-hook scrolling retains 120. No native pixel scrolling is claimed.

The timing log also records horizontal wheel totals and aggregate injected Alt, GUI and Tab key-down counts while remote. To diagnose three-finger switching, perform that gesture alone, stop capture and inspect the counts. They are suggestive, not proof of origin. No native pinch or three-finger recognition is implemented; no registry changes are made.
