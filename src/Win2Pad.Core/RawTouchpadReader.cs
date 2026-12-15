using System.Runtime.InteropServices;

namespace Win2Pad.Core;

/// <summary>Experimental reader for parallel precision-touchpad HID contact frames.
/// Hybrid/serial frames are counted but not interpreted until they can be assembled safely.</summary>
internal sealed class RawTouchpadReader
{
    private const uint RidInput = 0x10000003, Preparsed = 0x20000005;
    private const int Success = 0x110000;
    private readonly Dictionary<IntPtr, Device?> _devices = new();
    private long _reports, _complete, _partial, _unreadable;
    private int _maxContacts;

    [StructLayout(LayoutKind.Sequential)]
    private struct Header { public uint Type, Size; public IntPtr Device, Param; }
    [StructLayout(LayoutKind.Sequential)]
    private struct Caps
    {
        public ushort Usage, Page, InputLength, OutputLength, FeatureLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)] public ushort[] Reserved;
        public ushort Links, InputButtons, InputValues, InputIndices, OutputButtons, OutputValues, OutputIndices,
            FeatureButtons, FeatureValues, FeatureIndices;
    }

    // HIDP_VALUE_CAPS is 72 bytes; these fields are from hidpi.h.
    [StructLayout(LayoutKind.Explicit, Size = 72)]
    private struct ValueCaps
    {
        [FieldOffset(6)] public ushort Link;
        [FieldOffset(40)] public int LogicalMin;
        [FieldOffset(44)] public int LogicalMax;
    }

    private sealed record ContactLink(ushort Link, int XMin, int XMax, int YMin, int YMax);
    private sealed record Device(byte[] Data, ContactLink[] Links);

    public unsafe bool Read(IntPtr handle, Action<TouchContact[]> onFrame)
    {
        var hs = (uint)Marshal.SizeOf<Header>();
        Header header = default;
        // RID_HEADER reads just the fixed header without allocating the full packet.
        var headSize = hs;
        if (GetRawInputData(handle, 0x10000005, (IntPtr)(&header), ref headSize, hs) != hs || header.Type != 2)
            return false;
        uint size = 0;
        if (GetRawInputData(handle, RidInput, IntPtr.Zero, ref size, hs) == uint.MaxValue ||
            size < hs + 8 || size > 65536) { _unreadable++; return true; }
        var bytes = new byte[(int)size];
        fixed (byte* ptr = bytes)
        {
            var read = GetRawInputData(handle, RidInput, (IntPtr)ptr, ref size, hs);
            if (read == uint.MaxValue || read < hs + 8 || read > bytes.Length) { _unreadable++; return true; }
            var length = *(uint*)(ptr + hs);
            var count = *(uint*)(ptr + hs + 4);
            if (length == 0 || (ulong)length * count > read - hs - 8) { _unreadable++; return true; }
            var device = GetDevice(header.Device);
            if (device is null) { _unreadable++; return true; }
            fixed (byte* pp = device.Data)
            {
                for (uint i = 0; i < count; i++)
                {
                    _reports++;
                    var report = new byte[(int)length];
                    Marshal.Copy((IntPtr)(ptr + hs + 8 + i * length), report, 0, report.Length);
                    if (!Value((IntPtr)pp, report, 0x0D, 0, 0x54, out var expected) || expected > 10)
                    { _partial++; continue; }
                    _maxContacts = Math.Max(_maxContacts, (int)expected);
                    if (expected == 0) { _complete++; onFrame([]); continue; }
                    var contacts = new List<TouchContact>();
                    foreach (var link in device.Links)
                    {
                        var usages = new ushort[32];
                        uint used = (uint)usages.Length;
                        if (HidP_GetUsages(0, 0x0D, link.Link, usages, ref used, (IntPtr)pp, report, length) != Success ||
                            !usages.Take((int)Math.Min(used, (uint)usages.Length)).Contains((ushort)0x42)) continue;
                        if (!Value((IntPtr)pp, report, 0x0D, link.Link, 0x51, out var id) ||
                            !Value((IntPtr)pp, report, 1, link.Link, 0x30, out var x) ||
                            !Value((IntPtr)pp, report, 1, link.Link, 0x31, out var y)) continue;
                        contacts.Add(new TouchContact((int)id,
                            Normalize(x, link.XMin, link.XMax), Normalize(y, link.YMin, link.YMax)));
                    }
                    if (contacts.Count != expected || contacts.Select(c => c.Id).Distinct().Count() != expected)
                    { _partial++; continue; }
                    _complete++;
                    onFrame(contacts.ToArray());
                }
            }
        }
        return true;
    }

    private static double Normalize(uint raw, int min, int max) =>
        Math.Clamp(((double)raw - min) / ((double)max - min), 0, 1);

    private unsafe Device? GetDevice(IntPtr handle)
    {
        if (_devices.TryGetValue(handle, out var known)) return known;
        if (handle == IntPtr.Zero) return null;
        uint size = 0;
        GetRawInputDeviceInfo(handle, Preparsed, IntPtr.Zero, ref size);
        if (size == 0 || size > 65536) return _devices[handle] = null;
        var data = new byte[(int)size];
        fixed (byte* pp = data)
        {
            if (GetRawInputDeviceInfo(handle, Preparsed, (IntPtr)pp, ref size) == uint.MaxValue ||
                HidP_GetCaps((IntPtr)pp, out var caps) != Success || caps.Page != 0x0D || caps.Usage != 5 ||
                caps.InputValues == 0 || caps.InputValues > 1024) return _devices[handle] = null;
            var links = new List<ContactLink>();
            for (ushort link = 1; link < caps.Links && link < 256; link++)
            {
                var x = Range((IntPtr)pp, caps.InputValues, link, 0x30);
                var y = Range((IntPtr)pp, caps.InputValues, link, 0x31);
                if (x is { } a && y is { } b) links.Add(new(link, a.LogicalMin, a.LogicalMax, b.LogicalMin, b.LogicalMax));
            }
            return _devices[handle] = new Device(data, links.ToArray());
        }
    }

    private static ValueCaps? Range(IntPtr pp, ushort count, ushort link, ushort usage)
    {
        var caps = new ValueCaps[count];
        if (HidP_GetSpecificValueCaps(0, 1, link, usage, caps, ref count, pp) != Success || count == 0)
            return null;
        var c = caps[0];
        return c.LogicalMax > c.LogicalMin ? c : null;
    }

    private static bool Value(IntPtr pp, byte[] report, ushort page, ushort link, ushort usage, out uint value) =>
        HidP_GetUsageValue(0, page, link, usage, out value, pp, report, (uint)report.Length) == Success;

    public override string ToString() =>
        $"reports={_reports}; complete={_complete}; partial={_partial}; unreadable={_unreadable}; max contacts={_maxContacts}";

    [DllImport("user32.dll")] private static extern uint GetRawInputData(IntPtr handle, uint command, IntPtr data, ref uint size, uint headerSize);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern uint GetRawInputDeviceInfo(IntPtr handle, uint command, IntPtr data, ref uint size);
    [DllImport("hid.dll")] private static extern int HidP_GetCaps(IntPtr pp, out Caps caps);
    [DllImport("hid.dll")] private static extern int HidP_GetSpecificValueCaps(int type, ushort page, ushort link, ushort usage, [Out] ValueCaps[] caps, ref ushort count, IntPtr pp);
    [DllImport("hid.dll")] private static extern int HidP_GetUsageValue(int type, ushort page, ushort link, ushort usage, out uint value, IntPtr pp, byte[] report, uint length);
    [DllImport("hid.dll")] private static extern int HidP_GetUsages(int type, ushort page, ushort link, [Out] ushort[] usages, ref uint count, IntPtr pp, byte[] report, uint length);
}
