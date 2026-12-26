using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PulseOverlay
{
    internal static class Program
    {
        private const string MutexName = "Local\\PulseOverlay_7F3A9C1E_SingleInstance";
        public const string WindowClassName = "PulseOverlayWindow";

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    IntPtr existing = FindWindow(null, "Pulse 性能小窗");
                    if (existing != IntPtr.Zero)
                    {
                        // HWND_TOPMOST, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE
                        SetWindowPos(existing, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
                    }
                    return;
                }

                try
                {
                    // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                    if (!SetProcessDpiAwarenessContext(new IntPtr(-4)))
                    {
                        SetProcessDPIAware();
                    }
                }
                catch
                {
                    try { SetProcessDPIAware(); } catch { }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new OverlayForm());
                GC.KeepAlive(mutex);
            }
        }
    }

    internal static class NativeMethods
    {
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_POPUP = unchecked((int)0x80000000);

        public const int WM_NCHITTEST = 0x0084;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_CAPTURECHANGED = 0x0215;
        public const int WM_SETCURSOR = 0x0020;
        public const int WM_MOUSEACTIVATE = 0x0021;
        public const int WM_DISPLAYCHANGE = 0x007E;
        public const int WM_DPICHANGED = 0x02E0;
        public const int WM_WINDOWPOSCHANGING = 0x0046;
        public const int HTCLIENT = 1;
        public const int HTTRANSPARENT = -1;
        public const int MA_NOACTIVATE = 3;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        public const int ULW_ALPHA = 0x02;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr SetCapture(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern uint GetDpiForSystem();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool EnumDisplaySettings(string lpszDeviceName, int iModeNum, IntPtr lpDevMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("ole32.dll")]
        public static extern int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

        [DllImport("ole32.dll")]
        public static extern void CoUninitialize();

        [StructLayout(LayoutKind.Sequential)]
        public struct FILETIME
        {
            public uint LowDateTime;
            public uint HighDateTime;
            public ulong ToUInt64() { return ((ulong)HighDateTime << 32) | LowDateTime; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
    }

    internal static class LayeredRenderer
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE
        {
            public int cx;
            public int cy;
            public SIZE(int w, int h) { cx = w; cy = h; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        public static void Present(IntPtr hwnd, int x, int y, Bitmap bitmap)
        {
            IntPtr screenDc = IntPtr.Zero;
            IntPtr memDc = IntPtr.Zero;
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;
            try
            {
                screenDc = GetDC(IntPtr.Zero);
                memDc = CreateCompatibleDC(screenDc);
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0, 0, 0, 0));
                oldBitmap = SelectObject(memDc, hBitmap);

                // Keep topmost without moving/sizing/activating here; ULW moves+sizes atomically with pixels
                SetWindowPos(hwnd, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);

                BLENDFUNCTION blend = new BLENDFUNCTION();
                blend.BlendOp = NativeMethods.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;

                POINT dstPt = new POINT(x, y);
                SIZE sz = new SIZE(bitmap.Width, bitmap.Height);
                POINT srcPt = new POINT(0, 0);
                UpdateLayeredWindow(hwnd, IntPtr.Zero, ref dstPt, ref sz, memDc, ref srcPt, 0, ref blend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero && memDc != IntPtr.Zero) SelectObject(memDc, oldBitmap);
                if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
                if (memDc != IntPtr.Zero) DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) ReleaseDC(IntPtr.Zero, screenDc);
            }
        }
    }

    internal sealed class CpuMemorySampler
    {
        private ulong _prevIdle, _prevKernel, _prevUser;
        private double _smoothCpu = -1;

        public CpuMemorySampler()
        {
            NativeMethods.FILETIME idle, kernel, user;
            NativeMethods.GetSystemTimes(out idle, out kernel, out user);
            _prevIdle = idle.ToUInt64();
            _prevKernel = kernel.ToUInt64();
            _prevUser = user.ToUInt64();
        }

        private void SampleCpu(out double value)
        {
            NativeMethods.FILETIME idle, kernel, user;
            NativeMethods.GetSystemTimes(out idle, out kernel, out user);
            ulong i = idle.ToUInt64(), k = kernel.ToUInt64(), u = user.ToUInt64();
            ulong di = i >= _prevIdle ? i - _prevIdle : 0;
            ulong dk = k >= _prevKernel ? k - _prevKernel : 0;
            ulong du = u >= _prevUser ? u - _prevUser : 0;
            _prevIdle = i; _prevKernel = k; _prevUser = u;
            ulong total = dk + du;
            double raw = 0;
            if (total > 0)
            {
                double busy = (double)total - (double)di;
                raw = busy * 100.0 / (double)total;
            }
            if (raw < 0) raw = 0;
            if (raw > 100) raw = 100;
            double next = _smoothCpu < 0 ? raw : (_smoothCpu * 0.45 + raw * 0.55);
            _smoothCpu = next;
            value = next;
        }

        public int SampleCpuPercent()
        {
            double v;
            SampleCpu(out v);
            if (v < 0) v = 0;
            return Math.Min(100, Math.Max(0, (int)Math.Round(v)));
        }

        public int SampleMemoryPercent()
        {
            NativeMethods.MEMORYSTATUSEX ms = new NativeMethods.MEMORYSTATUSEX();
            ms.dwLength = (uint)Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX));
            if (NativeMethods.GlobalMemoryStatusEx(ref ms))
            {
                return Math.Min(100, Math.Max(0, (int)ms.dwMemoryLoad));
            }
            return 0;
        }

        public string MemoryDetailGb()
        {
            NativeMethods.MEMORYSTATUSEX ms = new NativeMethods.MEMORYSTATUSEX();
            ms.dwLength = (uint)Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX));
            if (NativeMethods.GlobalMemoryStatusEx(ref ms))
            {
                double total = ms.ullTotalPhys / 1073741824.0;
                double used = (ms.ullTotalPhys - ms.ullAvailPhys) / 1073741824.0;
                return used.ToString("0.0") + " / " + total.ToString("0.0") + " GB";
            }
            return "";
        }
    }

    /// <summary>
    /// GPU utilization via Windows PDH English counter names (\GPU Engine(*)\Utilization Percentage).
    /// - Language-neutral English paths work on Chinese and English Windows alike.
    /// - Only physical hardware adapters (DXGI LUIDs with non-zero VRAM, non-software) are counted,
    ///   filtering out virtual display adapters and Microsoft Basic Render Driver instances.
    /// - Per-GPU per-engine-type sums are capped to 100 and maxed (Task Manager style).
    /// - Runs on a background BelowNormal thread so a slow counter can never freeze the overlay UI.
    /// </summary>
    internal sealed class GpuUsageSampler : IDisposable
    {
        [DllImport("d3d11.dll")]
        private static extern int D3D11CreateDevice(IntPtr pAdapter, int DriverType, IntPtr Software, uint Flags, IntPtr pFeatureLevels, uint FeatureLevels, uint SDKVersion, out IntPtr ppDevice, IntPtr pFeatureLevel, out IntPtr ppImmediateContext);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int QI_t(IntPtr p, ref Guid riid, out IntPtr ppv);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate uint Rel_t(IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetParent_t(IntPtr p, ref Guid riid, out IntPtr ppv);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetAdapter_t(IntPtr p, out IntPtr ppAdapter);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumAdapters_t(IntPtr p, uint idx, out IntPtr ppAdapter);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetDesc_t(IntPtr p, IntPtr desc);

        [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
        private static extern int PdhOpenQueryW(string szDataSource, IntPtr dwUserData, out IntPtr phQuery);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
        private static extern int PdhAddEnglishCounterW(IntPtr hQuery, string szFullCounterPath, IntPtr dwUserData, out IntPtr phCounter);
        [DllImport("pdh.dll")]
        private static extern int PdhCollectQueryData(IntPtr hQuery);
        [DllImport("pdh.dll")]
        private static extern int PdhGetFormattedCounterArrayW(IntPtr hCounter, uint dwFormat, ref uint lpdwBufferSize, out uint lpdwItemCount, IntPtr ItemBuffer);
        [DllImport("pdh.dll")]
        private static extern int PdhCloseQuery(IntPtr hQuery);

        private const uint PDH_FMT_DOUBLE = 0x00000200;

        private volatile bool _running = true;
        private volatile int _gpu = -1; // -1 = unavailable
        private Thread _thread;
        private HashSet<string> _hwLuids;

        public int Utilization { get { return _gpu; } }
        public bool Available { get { return _gpu >= 0; } }

        public GpuUsageSampler()
        {
            // Keep main/UI thread snappy: detect physical GPU LUIDs on the worker thread too.
            _hwLuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _thread = new Thread(Worker);
            _thread.IsBackground = true;
            _thread.Name = "PulseGPU";
            // Use Normal priority: PDH perflib enumeration uses internal worker locks that
            // suffer priority inversion if called from a BelowNormal thread.
            _thread.Priority = ThreadPriority.Normal;
            _thread.Start();
        }

        private static IntPtr VtableEntry(IntPtr obj, int slot)
        {
            return Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj), slot * IntPtr.Size);
        }

        private static T GetDelegate<T>(IntPtr obj, int slot) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(VtableEntry(obj, slot), typeof(T));
        }

        private static void SafeRelease(IntPtr obj)
        {
            if (obj != IntPtr.Zero)
            {
                try { GetDelegate<Rel_t>(obj, 2)(obj); } catch { }
            }
        }

        private static HashSet<string> DetectHardwareGpuLuids()
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            IntPtr dev = IntPtr.Zero, ctx = IntPtr.Zero, dxgiDev = IntPtr.Zero, ad0 = IntPtr.Zero, fac = IntPtr.Zero;
            try
            {
                // D3D_DRIVER_TYPE_HARDWARE = 1, D3D11_SDK_VERSION = 7
                int hr = D3D11CreateDevice(IntPtr.Zero, 1, IntPtr.Zero, 0, IntPtr.Zero, 0, 7, out dev, IntPtr.Zero, out ctx);
                if (hr < 0 || dev == IntPtr.Zero) return set;
                Guid iidDxgiDev = new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
                Guid iidFac = new Guid("7b7166ec-21c7-44ae-b21a-c9ae321ae369");
                if (GetDelegate<QI_t>(dev, 0)(dev, ref iidDxgiDev, out dxgiDev) < 0 || dxgiDev == IntPtr.Zero) return set;
                // IDXGIDevice::GetAdapter = slot 7, IDXGIObject::GetParent = slot 6
                if (GetDelegate<GetAdapter_t>(dxgiDev, 7)(dxgiDev, out ad0) < 0 || ad0 == IntPtr.Zero) return set;
                if (GetDelegate<GetParent_t>(ad0, 6)(ad0, ref iidFac, out fac) < 0 || fac == IntPtr.Zero) return set;

                // DXGI_ADAPTER_DESC offsets (Description[128] + 4xUINT = 272):
                // SIZE_T*3 (24 on x64, 12 on x86), LUID (LowPart uint, HighPart uint), Flags (uint)
                int vramOff = 272;
                int luidOff = vramOff + 3 * IntPtr.Size; // 296 on x64, 284 on x86
                if (luidOff + 12 > 320) return set;

                for (uint i = 0; i < 32; i++)
                {
                    IntPtr ad;
                    int ehr = GetDelegate<EnumAdapters_t>(fac, 7)(fac, i, out ad);
                    if (ehr < 0 || ad == IntPtr.Zero) break;
                    IntPtr buf = Marshal.AllocHGlobal(320);
                    try
                    {
                        for (int b = 0; b < 320; b++) Marshal.WriteByte(buf, b, 0);
                        if (GetDelegate<GetDesc_t>(ad, 8)(ad, buf) >= 0)
                        {
                            ulong vram = IntPtr.Size == 8
                                ? (ulong)Marshal.ReadInt64(buf, vramOff)
                                : (uint)Marshal.ReadInt32(buf, vramOff);
                            uint low = (uint)Marshal.ReadInt32(buf, luidOff);
                            uint high = (uint)Marshal.ReadInt32(buf, luidOff + 4);
                            uint flags = (uint)Marshal.ReadInt32(buf, luidOff + 8);
                            // Exclude software flag and 0-VRAM adapters (e.g. Microsoft Basic Render Driver)
                            if ((flags & 2) == 0 && vram > 0)
                            {
                                set.Add(high.ToString("X8") + "_" + low.ToString("X8"));
                            }
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(buf);
                        SafeRelease(ad);
                    }
                }
            }
            catch { }
            finally
            {
                SafeRelease(fac);
                SafeRelease(ad0);
                SafeRelease(dxgiDev);
                SafeRelease(ctx);
                SafeRelease(dev);
            }
            return set;
        }

        private void Worker()
        {
            try { _hwLuids = DetectHardwareGpuLuids(); } catch { _hwLuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
            IntPtr q = IntPtr.Zero;
            try
            {
                if (PdhOpenQueryW(null, IntPtr.Zero, out q) != 0 || q == IntPtr.Zero) return;
                IntPtr counter;
                if (PdhAddEnglishCounterW(q, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out counter) != 0 || counter == IntPtr.Zero)
                    return;

                PdhCollectQueryData(q);
                while (_running)
                {
                    Thread.Sleep(850);
                    if (!_running) break;
                    if (PdhCollectQueryData(q) != 0) continue;
                    int val = ComputeGpuPercent(counter);
                    if (val >= 0) _gpu = val;
                }
            }
            catch { }
            finally
            {
                if (q != IntPtr.Zero)
                {
                    try { PdhCloseQuery(q); } catch { }
                }
            }
        }

        private int ComputeGpuPercent(IntPtr counter)
        {
            uint bufSize = 0, count = 0;
            PdhGetFormattedCounterArrayW(counter, PDH_FMT_DOUBLE, ref bufSize, out count, IntPtr.Zero);
            if (bufSize == 0) return -1;

            IntPtr buf = Marshal.AllocHGlobal((int)bufSize);
            try
            {
                int r = PdhGetFormattedCounterArrayW(counter, PDH_FMT_DOUBLE, ref bufSize, out count, buf);
                if (r != 0 || count == 0) return -1;

                // PDH_FMT_COUNTERVALUE_ITEM_W layout (Pack=8):
                // offset 0: LPWSTR szName (IntPtr)
                // FmtValue aligned to 8 -> CStatus (uint) at offset 8, doubleValue at offset 16; stride 24 on x64/x86.
                int stride = 24;
                long baseAddr = buf.ToInt64();

                Dictionary<string, double> engineSums = new Dictionary<string, double>();
                for (int i = 0; i < (int)count; i++)
                {
                    IntPtr itemPtr = new IntPtr(baseAddr + i * stride);
                    IntPtr namePtr = Marshal.ReadIntPtr(itemPtr, 0);
                    if (namePtr == IntPtr.Zero) continue;
                    string name = Marshal.PtrToStringUni(namePtr);
                    if (string.IsNullOrEmpty(name)) continue;
                    uint status = (uint)Marshal.ReadInt32(itemPtr, 8);
                    if (status != 0) continue;
                    double val = BitConverter.Int64BitsToDouble(Marshal.ReadInt64(itemPtr, 16));
                    if (val <= 0) continue;

                    int lIdx = name.IndexOf("luid_", StringComparison.Ordinal);
                    int physIdx = name.IndexOf("_phys_", StringComparison.Ordinal);
                    int etIdx = name.LastIndexOf("_engtype_", StringComparison.Ordinal);
                    if (lIdx < 0 || physIdx <= lIdx + 5 || etIdx < 0) continue;

                    string luid = name.Substring(lIdx + 5, physIdx - (lIdx + 5)).Replace("0x", "").Replace("0X", "").ToUpperInvariant();
                    if (_hwLuids.Count > 0)
                    {
                        if (!_hwLuids.Contains(luid)) continue;
                    }

                    string engineType = name.Substring(etIdx + 9);
                    string key = luid + "|" + engineType;
                    double prev;
                    engineSums.TryGetValue(key, out prev);
                    engineSums[key] = prev + val;
                }

                double best = 0;
                foreach (KeyValuePair<string, double> kv in engineSums)
                {
                    double v = kv.Value;
                    if (v > 100.0) v = 100.0;
                    if (v > best) best = v;
                }
                return Math.Min(100, Math.Max(0, (int)Math.Round(best)));
            }
            catch { return -1; }
            finally { Marshal.FreeHGlobal(buf); }
        }

        public void Dispose()
        {
            _running = false;
            if (_thread != null) _thread.Join(1500);
        }
    }

    internal sealed class ScreenFpsMonitor : IDisposable
    {
        [DllImport("d3d11.dll")]
        private static extern int D3D11CreateDevice(IntPtr pAdapter, int DriverType, IntPtr Software, uint Flags, IntPtr pFeatureLevels, uint FeatureLevels, uint SDKVersion, out IntPtr ppDevice, IntPtr pFeatureLevel, IntPtr ppImmediateContext);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int QueryInterface_t(IntPtr p, ref Guid riid, out IntPtr ppv);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate uint Release_t(IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetAdapter_t(IntPtr p, out IntPtr ppAdapter);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumOutputs_t(IntPtr p, uint idx, out IntPtr ppOut);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int DuplicateOutput_t(IntPtr p, IntPtr dev, out IntPtr ppDup);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int AcquireNextFrame_t(IntPtr p, uint timeoutMs, IntPtr pFrameInfo, out IntPtr ppDesktopResource);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int ReleaseFrame_t(IntPtr p);

        private const int DXGI_ERROR_WAIT_TIMEOUT = unchecked((int)0x887A0027);
        private volatile bool _running = true;
        private volatile float _fps = 60f;
        private volatile bool _available = false;
        private Thread _thread;
        private int _maxHz = 60;

        public float Fps { get { return _fps; } }
        public bool IsAvailable { get { return _available; } }
        public int NominalRefreshHz { get { return _maxHz; } }

        public ScreenFpsMonitor()
        {
            _maxHz = DetectRefreshRate();
            _fps = _maxHz;
            _thread = new Thread(WorkerLoop);
            _thread.IsBackground = true;
            _thread.Name = "PulseFPS";
            _thread.Priority = ThreadPriority.BelowNormal;
            _thread.Start();
        }

        private static int DetectRefreshRate()
        {
            IntPtr buf = Marshal.AllocHGlobal(512);
            try
            {
                for (int i = 0; i < 512; i++) Marshal.WriteByte(buf, i, 0);
                Marshal.WriteInt16(buf, 68, 220); // dmSize
                Screen scr = Screen.PrimaryScreen;
                string devName = scr != null ? scr.DeviceName : null;
                if (NativeMethods.EnumDisplaySettings(devName, -1, buf))
                {
                    int hz = Marshal.ReadInt32(buf, 184);
                    if (hz > 0 && hz < 1000) return hz;
                }
            }
            catch { }
            finally { Marshal.FreeHGlobal(buf); }
            return 60;
        }

        private static IntPtr VtableEntry(IntPtr obj, int slot)
        {
            IntPtr vtbl = Marshal.ReadIntPtr(obj);
            return Marshal.ReadIntPtr(vtbl, slot * IntPtr.Size);
        }

        private static T GetDelegate<T>(IntPtr obj, int slot) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(VtableEntry(obj, slot), typeof(T));
        }

        private static void SafeRelease(IntPtr obj)
        {
            if (obj != IntPtr.Zero)
            {
                try { GetDelegate<Release_t>(obj, 2)(obj); } catch { }
            }
        }

        private bool InitDuplication(out IntPtr dev, out IntPtr dxgiDev, out IntPtr adapter, out IntPtr output, out IntPtr output1, out IntPtr dup)
        {
            dev = IntPtr.Zero; dxgiDev = IntPtr.Zero; adapter = IntPtr.Zero;
            output = IntPtr.Zero; output1 = IntPtr.Zero; dup = IntPtr.Zero;
            try
            {
                // D3D_DRIVER_TYPE_HARDWARE = 1, D3D11_SDK_VERSION = 7
                int hr = D3D11CreateDevice(IntPtr.Zero, 1, IntPtr.Zero, 0, IntPtr.Zero, 0, 7, out dev, IntPtr.Zero, IntPtr.Zero);
                if (hr < 0 || dev == IntPtr.Zero) return false;

                Guid iidDxgiDevice = new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
                Guid iidOutput1 = new Guid("00cddea8-939b-4b83-a340-a685226666cc");
                hr = GetDelegate<QueryInterface_t>(dev, 0)(dev, ref iidDxgiDevice, out dxgiDev);
                if (hr < 0 || dxgiDev == IntPtr.Zero) return false;
                hr = GetDelegate<GetAdapter_t>(dxgiDev, 7)(dxgiDev, out adapter);
                if (hr < 0 || adapter == IntPtr.Zero) return false;
                hr = GetDelegate<EnumOutputs_t>(adapter, 7)(adapter, 0, out output);
                if (hr < 0 || output == IntPtr.Zero) return false;
                hr = GetDelegate<QueryInterface_t>(output, 0)(output, ref iidOutput1, out output1);
                if (hr < 0 || output1 == IntPtr.Zero) return false;
                hr = GetDelegate<DuplicateOutput_t>(output1, 22)(output1, dev, out dup);
                if (hr < 0 || dup == IntPtr.Zero) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void WorkerLoop()
        {
            try { NativeMethods.CoInitializeEx(IntPtr.Zero, 0); } catch { } // COINIT_MULTITHREADED

            while (_running)
            {
                IntPtr dev, dxgiDev, adapter, output, output1, dup;
                bool ok = InitDuplication(out dev, out dxgiDev, out adapter, out output, out output1, out dup);
                if (!ok)
                {
                    _available = false;
                    _fps = _maxHz; // fallback to panel refresh rate while desktop duplication is unavailable
                    SafeRelease(dup); SafeRelease(output1); SafeRelease(output);
                    SafeRelease(adapter); SafeRelease(dxgiDev); SafeRelease(dev);
                    Thread.Sleep(2000);
                    continue;
                }

                _available = true;
                AcquireNextFrame_t acquire = GetDelegate<AcquireNextFrame_t>(dup, 8);
                ReleaseFrame_t releaseFrame = GetDelegate<ReleaseFrame_t>(dup, 14);
                IntPtr pInfo = Marshal.AllocHGlobal(64);
                Stopwatch winSw = Stopwatch.StartNew();
                long framesInWindow = 0;
                bool firstSample = true;
                bool sessionBroken = false;

                while (_running && !sessionBroken)
                {
                    IntPtr res;
                    int hr;
                    try
                    {
                        hr = acquire(dup, 40, pInfo, out res);
                    }
                    catch
                    {
                        break;
                    }

                    if (hr == 0)
                    {
                        int acc = Marshal.ReadInt32(pInfo, 16); // AccumulatedFrames (0 for pointer-only updates)
                        if (acc > 0) framesInWindow += acc;
                        if (res != IntPtr.Zero) SafeRelease(res);
                        releaseFrame(dup);
                    }
                    else if (hr == DXGI_ERROR_WAIT_TIMEOUT)
                    {
                        // normal idle timeout
                    }
                    else
                    {
                        // Access lost / mode switch / secure desktop / device reset -> reconnect
                        sessionBroken = true;
                        break;
                    }

                    double sec = winSw.Elapsed.TotalSeconds;
                    if (sec >= 0.35)
                    {
                        float raw = (float)(framesInWindow / sec);
                        if (raw < 0) raw = 0;
                        if (raw > 2000) raw = 2000;
                        _fps = firstSample ? raw : (_fps * 0.45f + raw * 0.55f);
                        firstSample = false;
                        framesInWindow = 0;
                        winSw.Restart();
                    }
                    Thread.Sleep(1);
                }

                _available = false;
                Marshal.FreeHGlobal(pInfo);
                SafeRelease(dup); SafeRelease(output1); SafeRelease(output);
                SafeRelease(adapter); SafeRelease(dxgiDev); SafeRelease(dev);
                if (_running) Thread.Sleep(1200);
            }

            try { NativeMethods.CoUninitialize(); } catch { }
        }

        public void Dispose()
        {
            _running = false;
            if (_thread != null && !_thread.Join(1500))
            {
                // background thread will exit on its own timeout
            }
        }
    }

    internal sealed class ThemeStyle
    {
        public string Key;
        public string Name;
        public string SubName;

        public Color BgTopRgb;
        public Color BgBottomRgb;
        public int BgAlphaIdle;
        public int BgAlphaHover;

        public Color BorderColor1;
        public Color BorderColor2;
        public bool HasBorderGradient;
        public int BorderAlphaIdle;
        public int BorderAlphaHover;

        public Color[] Dots;
        public Color[] Labels;
        public Color ValueColor;
        public Color UnitColor;

        public Color DividerRgb;
        public int DividerAlpha;
        public int DotGlowAlpha;

        public int CloseIdleFillAlpha;
        public Color CloseIdleFillRgb;
        public int CloseIdleBorderAlpha;
        public Color CloseIdleBorderRgb;
        public Color CloseIdleCrossRgb;

        public static Color Rgb(int r, int g, int b) { return Color.FromArgb(255, r, g, b); }

        public static ThemeStyle[] BuildAll()
        {
            List<ThemeStyle> list = new List<ThemeStyle>();

            // 1. Obsidian (default)
            ThemeStyle obsidian = new ThemeStyle();
            obsidian.Key = "obsidian";
            obsidian.Name = "曜石黑";
            obsidian.SubName = "经典深色 · 默认";
            obsidian.BgTopRgb = Rgb(29, 33, 46);
            obsidian.BgBottomRgb = Rgb(15, 17, 25);
            obsidian.BgAlphaIdle = 216; obsidian.BgAlphaHover = 234;
            obsidian.BorderColor1 = Rgb(255, 255, 255); obsidian.BorderColor2 = Rgb(255, 255, 255);
            obsidian.BorderAlphaIdle = 42; obsidian.BorderAlphaHover = 62;
            obsidian.Dots = new Color[] { Rgb(94, 234, 212), Rgb(167, 139, 250), Rgb(251, 146, 60), Rgb(56, 189, 248) };
            obsidian.Labels = (Color[])obsidian.Dots.Clone();
            obsidian.ValueColor = Rgb(242, 245, 250);
            obsidian.UnitColor = Rgb(156, 166, 186);
            obsidian.DividerRgb = Rgb(255, 255, 255); obsidian.DividerAlpha = 34;
            obsidian.DotGlowAlpha = 42;
            obsidian.CloseIdleFillAlpha = 33; obsidian.CloseIdleFillRgb = Rgb(255, 255, 255);
            obsidian.CloseIdleBorderAlpha = 61; obsidian.CloseIdleBorderRgb = Rgb(255, 255, 255);
            obsidian.CloseIdleCrossRgb = Rgb(226, 232, 240);
            list.Add(obsidian);

            // 2. Glacier (light frosted glass)
            ThemeStyle glacier = new ThemeStyle();
            glacier.Key = "glacier";
            glacier.Name = "冰川白";
            glacier.SubName = "浅色磨砂玻璃";
            glacier.BgTopRgb = Rgb(250, 252, 255);
            glacier.BgBottomRgb = Rgb(231, 237, 246);
            glacier.BgAlphaIdle = 228; glacier.BgAlphaHover = 245;
            glacier.BorderColor1 = Rgb(100, 116, 139); glacier.BorderColor2 = Rgb(100, 116, 139);
            glacier.BorderAlphaIdle = 52; glacier.BorderAlphaHover = 78;
            glacier.Dots = new Color[] { Rgb(13, 148, 136), Rgb(124, 58, 237), Rgb(234, 88, 12), Rgb(2, 132, 199) };
            glacier.Labels = (Color[])glacier.Dots.Clone();
            glacier.ValueColor = Rgb(15, 23, 42);
            glacier.UnitColor = Rgb(100, 116, 139);
            glacier.DividerRgb = Rgb(100, 116, 139); glacier.DividerAlpha = 38;
            glacier.DotGlowAlpha = 32;
            glacier.CloseIdleFillAlpha = 16; glacier.CloseIdleFillRgb = Rgb(15, 23, 42);
            glacier.CloseIdleBorderAlpha = 26; glacier.CloseIdleBorderRgb = Rgb(15, 23, 42);
            glacier.CloseIdleCrossRgb = Rgb(71, 85, 105);
            list.Add(glacier);

            // 3. Aurora (emerald-teal aurora glass)
            ThemeStyle aurora = new ThemeStyle();
            aurora.Key = "aurora";
            aurora.Name = "极光夜";
            aurora.SubName = "墨绿极光玻璃";
            aurora.BgTopRgb = Rgb(14, 40, 42);
            aurora.BgBottomRgb = Rgb(7, 22, 28);
            aurora.BgAlphaIdle = 222; aurora.BgAlphaHover = 238;
            aurora.BorderColor1 = Rgb(94, 234, 212); aurora.BorderColor2 = Rgb(94, 234, 212);
            aurora.BorderAlphaIdle = 58; aurora.BorderAlphaHover = 92;
            aurora.Dots = new Color[] { Rgb(52, 211, 153), Rgb(45, 212, 191), Rgb(163, 230, 53), Rgb(125, 211, 252) };
            aurora.Labels = (Color[])aurora.Dots.Clone();
            aurora.ValueColor = Rgb(236, 253, 245);
            aurora.UnitColor = Rgb(132, 196, 186);
            aurora.DividerRgb = Rgb(94, 234, 212); aurora.DividerAlpha = 34;
            aurora.DotGlowAlpha = 44;
            aurora.CloseIdleFillAlpha = 30; aurora.CloseIdleFillRgb = Rgb(255, 255, 255);
            aurora.CloseIdleBorderAlpha = 56; aurora.CloseIdleBorderRgb = Rgb(167, 243, 208);
            aurora.CloseIdleCrossRgb = Rgb(226, 252, 242);
            list.Add(aurora);

            // 4. Cyber Neon (dark violet + cyan-magenta gradient rim)
            ThemeStyle cyber = new ThemeStyle();
            cyber.Key = "cyber";
            cyber.Name = "霓虹赛博";
            cyber.SubName = "青紫霓虹渐变描边";
            cyber.BgTopRgb = Rgb(25, 14, 48);
            cyber.BgBottomRgb = Rgb(11, 7, 25);
            cyber.BgAlphaIdle = 232; cyber.BgAlphaHover = 244;
            cyber.BorderColor1 = Rgb(34, 211, 238); cyber.BorderColor2 = Rgb(232, 121, 249);
            cyber.HasBorderGradient = true;
            cyber.BorderAlphaIdle = 125; cyber.BorderAlphaHover = 180;
            cyber.Dots = new Color[] { Rgb(34, 211, 238), Rgb(232, 121, 249), Rgb(250, 204, 21), Rgb(167, 139, 250) };
            cyber.Labels = (Color[])cyber.Dots.Clone();
            cyber.ValueColor = Rgb(250, 245, 255);
            cyber.UnitColor = Rgb(186, 170, 220);
            cyber.DividerRgb = Rgb(232, 121, 249); cyber.DividerAlpha = 38;
            cyber.DotGlowAlpha = 52;
            cyber.CloseIdleFillAlpha = 26; cyber.CloseIdleFillRgb = Rgb(34, 211, 238);
            cyber.CloseIdleBorderAlpha = 90; cyber.CloseIdleBorderRgb = Rgb(34, 211, 238);
            cyber.CloseIdleCrossRgb = Rgb(224, 242, 254);
            list.Add(cyber);

            // 5. Sunset Amber (warm espresso-bronze glass)
            ThemeStyle amber = new ThemeStyle();
            amber.Key = "sunset";
            amber.Name = "落日琥珀";
            amber.SubName = "暖棕琥珀质感";
            amber.BgTopRgb = Rgb(52, 32, 22);
            amber.BgBottomRgb = Rgb(28, 17, 15);
            amber.BgAlphaIdle = 224; amber.BgAlphaHover = 240;
            amber.BorderColor1 = Rgb(251, 191, 36); amber.BorderColor2 = Rgb(251, 191, 36);
            amber.BorderAlphaIdle = 58; amber.BorderAlphaHover = 90;
            amber.Dots = new Color[] { Rgb(251, 191, 36), Rgb(251, 146, 60), Rgb(251, 113, 133), Rgb(254, 215, 170) };
            amber.Labels = new Color[] { Rgb(251, 191, 36), Rgb(251, 146, 60), Rgb(251, 113, 133), Rgb(253, 186, 116) };
            amber.ValueColor = Rgb(255, 247, 237);
            amber.UnitColor = Rgb(214, 179, 152);
            amber.DividerRgb = Rgb(251, 191, 36); amber.DividerAlpha = 34;
            amber.DotGlowAlpha = 44;
            amber.CloseIdleFillAlpha = 30; amber.CloseIdleFillRgb = Rgb(251, 191, 36);
            amber.CloseIdleBorderAlpha = 56; amber.CloseIdleBorderRgb = Rgb(251, 191, 36);
            amber.CloseIdleCrossRgb = Rgb(255, 237, 213);
            list.Add(amber);

            // 6. Ghost Mono (ultra low-presence monochrome translucent)
            ThemeStyle mono = new ThemeStyle();
            mono.Key = "mono";
            mono.Name = "隐灰极简";
            mono.SubName = "半透灰阶 · 最低存在感";
            mono.BgTopRgb = Rgb(30, 31, 34);
            mono.BgBottomRgb = Rgb(18, 19, 22);
            mono.BgAlphaIdle = 168; mono.BgAlphaHover = 210;
            mono.BorderColor1 = Rgb(255, 255, 255); mono.BorderColor2 = Rgb(255, 255, 255);
            mono.BorderAlphaIdle = 26; mono.BorderAlphaHover = 44;
            mono.Dots = new Color[] { Rgb(196, 202, 212), Rgb(186, 192, 202), Rgb(206, 212, 222), Rgb(180, 186, 196) };
            mono.Labels = new Color[] { Rgb(158, 164, 176), Rgb(152, 158, 170), Rgb(162, 168, 180), Rgb(150, 156, 168) };
            mono.ValueColor = Rgb(238, 240, 244);
            mono.UnitColor = Rgb(138, 144, 154);
            mono.DividerRgb = Rgb(255, 255, 255); mono.DividerAlpha = 24;
            mono.DotGlowAlpha = 18;
            mono.CloseIdleFillAlpha = 24; mono.CloseIdleFillRgb = Rgb(255, 255, 255);
            mono.CloseIdleBorderAlpha = 44; mono.CloseIdleBorderRgb = Rgb(255, 255, 255);
            mono.CloseIdleCrossRgb = Rgb(226, 232, 240);
            list.Add(mono);

            return list.ToArray();
        }
    }

    internal sealed class ThemeMenuColors
    {
        public Color BackColor;
        public Color BorderColor;
        public Color TextColor;
        public Color MutedColor;
        public Color SelectionBack;
        public Color SelectionBorder;
        public Color SeparatorColor;
    }

    internal sealed class PulseMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly ThemeMenuColors _colors;

        public PulseMenuRenderer(ThemeStyle theme) : base(new PulseColorTable(theme))
        {
            _colors = BuildMenuColors(theme);
        }

        public static ThemeMenuColors BuildMenuColors(ThemeStyle theme)
        {
            ThemeMenuColors c = new ThemeMenuColors();
            c.BackColor = theme.BgBottomRgb;
            c.TextColor = theme.ValueColor;
            c.MutedColor = theme.UnitColor;

            if (theme.Key == "glacier")
            {
                c.BackColor = ThemeStyle.Rgb(248, 250, 253);
                c.SelectionBack = ThemeStyle.Rgb(232, 238, 247);
                c.SelectionBorder = ThemeStyle.Rgb(203, 213, 225);
                c.BorderColor = ThemeStyle.Rgb(203, 213, 225);
                c.SeparatorColor = ThemeStyle.Rgb(226, 232, 240);
            }
            else
            {
                Color acc = theme.Dots[0];
                c.SelectionBack = Blend(c.BackColor, acc, 0.22);
                c.SelectionBorder = Blend(c.BackColor, acc, 0.45);
                c.BorderColor = Blend(c.BackColor, acc, 0.35);
                c.SeparatorColor = Color.FromArgb(50, theme.DividerRgb);
            }
            return c;
        }

        private static Color Blend(Color a, Color b, double t)
        {
            int r = (int)Math.Round(a.R + (b.R - a.R) * t);
            int g = (int)Math.Round(a.G + (b.G - a.G) * t);
            int bl = (int)Math.Round(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, bl);
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(_colors.BackColor))
            {
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(_colors.BorderColor, 1f))
            {
                Rectangle r = e.AffectedBounds;
                r.Width -= 1; r.Height -= 1;
                e.Graphics.DrawRectangle(p, r);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle r = new Rectangle(Point.Empty, e.Item.Size);
            if (e.Item.Selected && e.Item.Enabled)
            {
                using (SolidBrush b = new SolidBrush(_colors.SelectionBack))
                using (Pen p = new Pen(_colors.SelectionBorder, 1f))
                {
                    Rectangle inner = new Rectangle(r.X + 3, r.Y + 2, r.Width - 6, r.Height - 4);
                    e.Graphics.FillRectangle(b, inner);
                    e.Graphics.DrawRectangle(p, inner);
                }
            }
            else if (e.Item.Enabled)
            {
                using (SolidBrush b = new SolidBrush(_colors.BackColor))
                {
                    e.Graphics.FillRectangle(b, r);
                }
            }

            ToolStripMenuItem mi = e.Item as ToolStripMenuItem;
            if (mi != null && mi.Checked && mi.Tag != null)
            {
                ThemeStyle cur = null;
                int idx = (int)mi.Tag;
                if (idx >= 0)
                {
                    ThemeStyle[] all = ThemeStyle.BuildAll();
                    if (idx < all.Length) cur = all[idx];
                }
                Color dotC = cur != null ? cur.Dots[0] : ThemeStyle.Rgb(94, 234, 212);
                using (SolidBrush db = new SolidBrush(dotC))
                {
                    int cy = r.Y + r.Height / 2;
                    int cx = r.Right - 14;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillEllipse(db, cx - 3, cy - 3, 7, 7);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? _colors.TextColor : _colors.MutedColor;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen p = new Pen(_colors.SeparatorColor, 1f))
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(p, 10, y, e.Item.Width - 10, y);
            }
        }
    }

    internal sealed class PulseColorTable : ProfessionalColorTable
    {
        private readonly ThemeMenuColors _c;
        public PulseColorTable(ThemeStyle theme)
        {
            _c = PulseMenuRenderer.BuildMenuColors(theme);
        }
        public override Color ToolStripDropDownBackground { get { return _c.BackColor; } }
        public override Color MenuBorder { get { return _c.BorderColor; } }
        public override Color MenuItemBorder { get { return _c.SelectionBorder; } }
        public override Color MenuItemSelected { get { return _c.SelectionBack; } }
        public override Color MenuItemSelectedGradientBegin { get { return _c.SelectionBack; } }
        public override Color MenuItemSelectedGradientEnd { get { return _c.SelectionBack; } }
        public override Color ImageMarginGradientBegin { get { return _c.BackColor; } }
        public override Color ImageMarginGradientMiddle { get { return _c.BackColor; } }
        public override Color ImageMarginGradientEnd { get { return _c.BackColor; } }
    }

    public sealed class OverlayForm : Form
    {
        private const int TimerSampleMs = 500;
        private const int TimerHoverMs = 25;
        private const double HoverSpeed = 11.5; // exponential approach per second
        private const int DefaultThemeIndex = 0;

        private readonly CpuMemorySampler _sys = new CpuMemorySampler();
        private readonly GpuUsageSampler _gpuMon = new GpuUsageSampler();
        private readonly ScreenFpsMonitor _fpsMon = new ScreenFpsMonitor();
        private readonly System.Windows.Forms.Timer _sampleTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer _hoverTimer = new System.Windows.Forms.Timer();

        private static readonly ThemeStyle[] Themes = ThemeStyle.BuildAll();
        private int _themeIndex = DefaultThemeIndex;
        private ContextMenuStrip _menu;
        private Font _menuFont;
        private Font _menuHeaderFont;
        private readonly List<Image> _menuIcons = new List<Image>();
        private IntPtr _prevForeground = IntPtr.Zero;

        private FontFamily _semiboldFamily;
        private FontFamily _regularFamily;
        private Font _fontLabel, _fontValue, _fontUnit, _fontClose;
        private Bitmap _measureBmp;
        private Graphics _measureG;
        private StringFormat _tightFmt;

        private float _scale = 1f;
        private int _contentW = 600; // natural body width without hover close slot (physical px)
        private int _bodyH = 54;
        private int _shadowMargin = 12;
        private double _hoverT = 0.0;
        private bool _hoverTarget = false;
        private int _wheelAccum = 0;

        private int _cpu = 0, _mem = 0, _gpu = -1, _fps = 60;
        private string _cpuText = "0", _memText = "0", _gpuText = "--", _fpsText = "60";

        private Rectangle _windowRect = Rectangle.Empty; // includes shadow margin
        private Rectangle _bodyRect = Rectangle.Empty;   // capsule visible body
        private float _closeCenterLocalX, _closeCenterLocalY, _closeRadius, _closeHitRadius;

        // Anchor: screen X of capsule right edge (stays fixed while hover expands leftwards) and top edge
        private int _anchorRight, _anchorTop;
        private bool _posInitialized = false;
        private float _groupW = 500f; // exact sum of segments + dividers (physical px)

        private bool _dragging = false;
        private bool _pressOnClose = false;
        private Point _dragStartCursor;
        private int _dragStartAnchorRight, _dragStartAnchorTop;

        private float PadX { get { return 12.5f * _scale; } }
        private float SideGap { get { return 9f * _scale; } }
        private ThemeStyle CurrentTheme { get { return Themes[_themeIndex]; } }

        public OverlayForm()
        {
            this.Text = "Pulse 性能小窗";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.AutoScaleMode = AutoScaleMode.None;
            this.StartPosition = FormStartPosition.Manual;

            _tightFmt = (StringFormat)StringFormat.GenericTypographic.Clone();
            _tightFmt.FormatFlags = StringFormatFlags.NoWrap;

            try { _semiboldFamily = new FontFamily("Segoe UI Semibold"); }
            catch { _semiboldFamily = new FontFamily("Segoe UI"); }
            _regularFamily = new FontFamily("Segoe UI");

            _measureBmp = new Bitmap(8, 8, PixelFormat.Format32bppPArgb);
            _measureG = Graphics.FromImage(_measureBmp);

            InitializeScaleAndFonts();
            LoadSavedPosition();
            RecomputeMetrics();
            BuildMenu();

            // Prime initial display values with a real short CPU sample interval
            Thread.Sleep(200);
            _cpu = _sys.SampleCpuPercent();
            _mem = _sys.SampleMemoryPercent();
            _fps = (int)Math.Round(_fpsMon.Fps);
            _gpu = _gpuMon.Utilization;
            SyncTextFields();
            RecomputeMetrics();

            _sampleTimer.Interval = TimerSampleMs;
            _sampleTimer.Tick += OnSampleTick;

            _hoverTimer.Interval = TimerHoverMs;
            _hoverTimer.Tick += OnHoverTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style = NativeMethods.WS_POPUP;
                cp.ExStyle = cp.ExStyle | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_LAYERED;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        private float GetScaleFactor()
        {
            try
            {
                if (this.IsHandleCreated)
                {
                    uint dpi = NativeMethods.GetDpiForWindow(this.Handle);
                    if (dpi > 0) return dpi / 96.0f;
                }
                uint sysDpi = NativeMethods.GetDpiForSystem();
                if (sysDpi > 0) return sysDpi / 96.0f;
            }
            catch { }
            float s = this.DeviceDpi / 96.0f;
            return s > 0.5f ? s : 1.0f;
        }

        private void InitializeScaleAndFonts()
        {
            _scale = GetScaleFactor();
            if (_fontLabel != null) _fontLabel.Dispose();
            if (_fontValue != null) _fontValue.Dispose();
            if (_fontUnit != null) _fontUnit.Dispose();
            if (_fontClose != null) _fontClose.Dispose();

            _fontLabel = new Font(_semiboldFamily, 8.0f * _scale, FontStyle.Regular, GraphicsUnit.Pixel);
            _fontValue = new Font(_semiboldFamily, 12.5f * _scale, FontStyle.Regular, GraphicsUnit.Pixel);
            _fontUnit = new Font(_regularFamily, 8.5f * _scale, FontStyle.Regular, GraphicsUnit.Pixel);
            _fontClose = new Font(_regularFamily, 11.5f * _scale, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        private float MeasureW(string s, Font f)
        {
            SizeF sz = _measureG.MeasureString(s, f, new PointF(0, 0), _tightFmt);
            return sz.Width;
        }

        private float MinValBoxWidth()
        {
            // Keep values anchored on a 2-digit box so 1..99 never jitters layout
            return MeasureW("88", _fontValue);
        }

        private float SegmentWidth(string label, string val, string unit)
        {
            float dotD = 5.0f * _scale;
            float dotGap = 4.2f * _scale;
            float lblValGap = 4.0f * _scale;
            float valBox = Math.Max(MeasureW(val, _fontValue), MinValBoxWidth());
            float w = dotD + dotGap + MeasureW(label, _fontLabel) + lblValGap + valBox;
            if (!string.IsNullOrEmpty(unit)) w += 1.2f * _scale + MeasureW(unit, _fontUnit);
            return w;
        }

        private void RecomputeMetrics()
        {
            _bodyH = (int)Math.Round(27f * _scale);
            _shadowMargin = (int)Math.Round(6f * _scale);
            _closeRadius = 7.25f * _scale;
            _closeHitRadius = 9.5f * _scale;

            float w1 = SegmentWidth("CPU", _cpuText, "%");
            float w2 = SegmentWidth("MEM", _memText, "%");
            float w3 = SegmentWidth("GPU", _gpuText, "%");
            float w4 = SegmentWidth("FPS", _fpsText, "");
            _groupW = w1 + w2 + w3 + w4 + 6f * SideGap; // 3 gaps * (2 * SideGap)
            _contentW = (int)Math.Ceiling(2f * PadX + _groupW);
        }

        private void SyncTextFields()
        {
            _cpuText = _cpu.ToString();
            _memText = _mem.ToString();
            _gpuText = _gpu < 0 ? "--" : _gpu.ToString();
            _fpsText = _fps.ToString();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InitializeScaleAndFonts();
            SyncTextFields();
            RecomputeMetrics();
            if (_posInitialized) ClampAnchorsToVisibleScreen();
            PositionAndDraw(true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            InitializeScaleAndFonts();
            SyncTextFields();
            RecomputeMetrics();
            PositionAndDraw(true);
            _sampleTimer.Start();
            _hoverTimer.Start();
            // Trim working set once startup allocations settle so footprint stays tiny
            this.BeginInvoke((MethodInvoker)delegate {
                try { NativeMethods.SetProcessWorkingSetSize(NativeMethods.GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1)); } catch { }
            });
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (!_windowRect.IsEmpty)
            {
                base.SetBoundsCore(_windowRect.X, _windowRect.Y, _windowRect.Width, _windowRect.Height, BoundsSpecified.All);
                return;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        private void OnSampleTick(object sender, EventArgs e)
        {
            int cpu = _sys.SampleCpuPercent();
            int mem = _sys.SampleMemoryPercent();
            int gpu = _gpuMon.Utilization;
            int fps = Math.Max(0, (int)Math.Round(_fpsMon.Fps));
            bool changed = cpu != _cpu || mem != _mem || gpu != _gpu || fps != _fps;
            _cpu = cpu; _mem = mem; _gpu = gpu; _fps = fps;
            if (changed)
            {
                SyncTextFields();
                RecomputeMetrics();
                PositionAndDraw(true);
            }
            else if ((DateTime.UtcNow.Ticks / TimeSpan.TicksPerSecond) % 3 == 0)
            {
                // gentle topmost keep-alive without focus steal
                NativeMethods.SetWindowPos(this.Handle, NativeMethods.HWND_TOPMOST,
                    0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }
        }

        private float GetCloseExtraWidth()
        {
            // Extra room added on hover = gap before close + 2*radius (keeps right inner pad equal to left pad)
            return 10f * _scale + 2f * _closeRadius;
        }

        private Point GetCloseCenterScreen()
        {
            float gapC = 10f * _scale;
            float localX = _shadowMargin + PadX + _groupW + gapC + _closeRadius;
            float localY = _shadowMargin + _bodyH * 0.5f;
            return new Point((int)Math.Round(_windowRect.X + localX), (int)Math.Round(_windowRect.Y + localY));
        }

        private bool IsInsideClose(Point screenPt)
        {
            if (_hoverT < 0.55 || _bodyRect.IsEmpty) return false;
            Point c = GetCloseCenterScreen();
            float dx = screenPt.X - c.X;
            float dy = screenPt.Y - c.Y;
            return (dx * dx + dy * dy) <= (_closeHitRadius * _closeHitRadius);
        }

        private void OnHoverTick(object sender, EventArgs e)
        {
            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt)) return;
            Point sp = new Point(pt.X, pt.Y);

            bool menuOpen = _menu != null && _menu.Visible;
            if (_dragging)
            {
                _hoverTarget = true;
                if (Math.Abs(1.0 - _hoverT) > 0.002)
                {
                    _hoverT = 1.0;
                    PositionAndDraw(true);
                }
                if (this.Cursor != Cursors.SizeAll) this.Cursor = Cursors.SizeAll;
                return;
            }

            bool insideBody = _bodyRect.Contains(sp);
            _hoverTarget = insideBody || menuOpen;

            double dt = 0.025;
            double diff = (_hoverTarget ? 1.0 : 0.0) - _hoverT;
            if (Math.Abs(diff) > 0.002)
            {
                _hoverT += diff * Math.Min(1.0, HoverSpeed * dt);
                if (Math.Abs((_hoverTarget ? 1.0 : 0.0) - _hoverT) < 0.004) _hoverT = _hoverTarget ? 1.0 : 0.0;
                PositionAndDraw(true);
            }

            Cursor wanted = Cursors.Default;
            if (IsInsideClose(sp)) wanted = Cursors.Hand;
            else if (insideBody) wanted = Cursors.SizeAll;
            if (this.Cursor != wanted)
            {
                this.Cursor = wanted;
                PositionAndDraw(true); // refresh X red highlight immediately when entering/leaving X
            }
        }

        private string GetPositionFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "position.ini");
        }

        private void LoadSavedPosition()
        {
            try
            {
                string p = GetPositionFilePath();
                if (!File.Exists(p)) return;
                string raw = File.ReadAllText(p).Trim();
                string[] parts = raw.Split(',');
                if (parts.Length >= 2)
                {
                    int r, t;
                    if (int.TryParse(parts[0], out r) && int.TryParse(parts[1], out t))
                    {
                        _anchorRight = r;
                        _anchorTop = t;
                        _posInitialized = true;
                    }
                }
                if (parts.Length >= 3)
                {
                    int ti;
                    if (int.TryParse(parts[2], out ti) && ti >= 0 && ti < Themes.Length)
                    {
                        _themeIndex = ti;
                    }
                }
                if (_posInitialized) ClampAnchorsToVisibleScreen();
            }
            catch { }
        }

        private void SavePosition()
        {
            try
            {
                string p = GetPositionFilePath();
                File.WriteAllText(p, _anchorRight.ToString() + "," + _anchorTop.ToString() + "," + _themeIndex.ToString());
            }
            catch { }
        }

        private void ClampAnchorsToVisibleScreen()
        {
            float closeExtra = GetCloseExtraWidth();
            int bodyW = (int)Math.Round(_contentW + closeExtra * _hoverT);
            int bodyH = _bodyH;
            Point approxCenter = new Point(_anchorRight - Math.Max(1, bodyW / 2), _anchorTop + bodyH / 2);
            Screen scr = Screen.FromPoint(approxCenter);
            if (scr == null) scr = Screen.PrimaryScreen;
            Rectangle b = scr.Bounds;
            int pad = Math.Max(2, (int)Math.Round(2f * _scale));

            int minRight = b.Left + bodyW + pad;
            int maxRight = b.Right - pad;
            if (_anchorRight < minRight) _anchorRight = minRight;
            if (_anchorRight > maxRight) _anchorRight = maxRight;

            int minTop = b.Top + pad;
            int maxTop = b.Bottom - bodyH - pad;
            if (minTop > maxTop) minTop = maxTop = b.Top;
            if (_anchorTop < minTop) _anchorTop = minTop;
            if (_anchorTop > maxTop) _anchorTop = maxTop;
        }

        private void ResetToDefaultPosition()
        {
            _posInitialized = false;
            PositionAndDraw(true);
            SavePosition();
        }

        private void ApplyTheme(int index, bool persist)
        {
            if (index < 0 || index >= Themes.Length) return;
            _themeIndex = index;
            RebuildMenuTheme();
            PositionAndDraw(true);
            if (persist) SavePosition();
        }

        private void CycleTheme(int direction)
        {
            int next = (_themeIndex + direction) % Themes.Length;
            if (next < 0) next += Themes.Length;
            ApplyTheme(next, true);
        }

        private string GetStartupShortcutPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Pulse 性能小窗.lnk");
        }

        private bool IsStartupEnabled()
        {
            try { return File.Exists(GetStartupShortcutPath()); }
            catch { return false; }
        }

        private void SetStartupEnabled(bool enable)
        {
            try
            {
                string lnk = GetStartupShortcutPath();
                if (!enable)
                {
                    if (File.Exists(lnk)) File.Delete(lnk);
                    return;
                }

                string exePath = Application.ExecutablePath;
                string workDir = Path.GetDirectoryName(exePath);
                Type wsType = Type.GetTypeFromProgID("WScript.Shell");
                if (wsType == null) return;
                object ws = null, sc = null;
                try
                {
                    ws = Activator.CreateInstance(wsType);
                    sc = wsType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, ws, new object[] { lnk });
                    if (sc != null)
                    {
                        Type st = sc.GetType();
                        st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { exePath });
                        st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
                        st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { exePath + ",0" });
                        st.InvokeMember("WindowStyle", BindingFlags.SetProperty, null, sc, new object[] { 1 });
                        st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { "Pulse 性能小窗（开机自启动）" });
                        st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
                    }
                }
                finally
                {
                    if (sc != null && Marshal.IsComObject(sc)) Marshal.FinalReleaseComObject(sc);
                    if (ws != null && Marshal.IsComObject(ws)) Marshal.FinalReleaseComObject(ws);
                }
            }
            catch { }
        }

        private void BuildMenu()
        {
            if (_menu != null)
            {
                _menu.Close();
                _menu.Dispose();
            }
            foreach (Image im in _menuIcons) im.Dispose();
            _menuIcons.Clear();

            if (_menuFont == null) _menuFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            if (_menuHeaderFont == null) _menuHeaderFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point);

            _menu = new ContextMenuStrip();
            _menu.Font = _menuFont;
            _menu.AutoClose = true;
            _menu.ShowImageMargin = true;
            _menu.ShowCheckMargin = false;

            ToolStripMenuItem themeRoot = new ToolStripMenuItem("主题风格");
            themeRoot.Font = _menuHeaderFont;
            for (int i = 0; i < Themes.Length; i++)
            {
                ThemeStyle t = Themes[i];
                ToolStripMenuItem mi = new ToolStripMenuItem(t.Name + "  ·  " + t.SubName);
                mi.Tag = i;
                mi.Checked = (i == _themeIndex);
                mi.Image = CreateThemeSwatch(t);
                int captured = i;
                mi.Click += delegate { ApplyTheme(captured, true); };
                themeRoot.DropDownItems.Add(mi);
            }

            ToolStripMenuItem resetItem = new ToolStripMenuItem("恢复右上角默认位置");
            resetItem.Click += delegate { ResetToDefaultPosition(); };

            ToolStripMenuItem startupItem = new ToolStripMenuItem("开机自动启动");
            startupItem.Checked = IsStartupEnabled();
            startupItem.CheckOnClick = false;
            startupItem.Click += delegate
            {
                bool next = !IsStartupEnabled();
                SetStartupEnabled(next);
                startupItem.Checked = IsStartupEnabled();
            };

            ToolStripMenuItem quitItem = new ToolStripMenuItem("退出小窗");
            quitItem.Click += delegate { this.Close(); };

            _menu.Items.Add(themeRoot);
            _menu.Items.Add(resetItem);
            _menu.Items.Add(startupItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(quitItem);

            _menu.Opening += delegate
            {
                foreach (ToolStripItem item in themeRoot.DropDownItems)
                {
                    ToolStripMenuItem tmi = item as ToolStripMenuItem;
                    if (tmi != null && tmi.Tag is int)
                    {
                        tmi.Checked = ((int)tmi.Tag == _themeIndex);
                    }
                }
                startupItem.Checked = IsStartupEnabled();
            };

            _menu.Closed += delegate
            {
                // Return foreground focus to the app the user came from (never yank focus if user clicked elsewhere)
                try
                {
                    IntPtr fg = NativeMethods.GetForegroundWindow();
                    if (_prevForeground != IntPtr.Zero && (fg == IntPtr.Zero || fg == this.Handle))
                    {
                        NativeMethods.SetForegroundWindow(_prevForeground);
                    }
                }
                catch { }
                PositionAndDraw(true);
            };

            RebuildMenuTheme();
        }

        private void RebuildMenuTheme()
        {
            if (_menu == null) return;
            ThemeStyle t = CurrentTheme;
            _menu.Renderer = new PulseMenuRenderer(t);
            _menu.BackColor = PulseMenuRenderer.BuildMenuColors(t).BackColor;
            _menu.ForeColor = t.ValueColor;
            foreach (ToolStripItem item in _menu.Items)
            {
                if (item is ToolStripMenuItem)
                {
                    ToolStripMenuItem mi = (ToolStripMenuItem)item;
                    foreach (ToolStripItem sub in mi.DropDownItems)
                    {
                        sub.BackColor = _menu.BackColor;
                        sub.ForeColor = t.ValueColor;
                    }
                }
            }
        }

        private Image CreateThemeSwatch(ThemeStyle t)
        {
            Bitmap bmp = new Bitmap(16, 16, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush bg = new SolidBrush(t.BgBottomRgb))
                using (Pen pen = new Pen(t.Dots[0], 1.2f))
                {
                    g.FillEllipse(bg, 1, 1, 14, 14);
                    g.DrawEllipse(pen, 1, 1, 14, 14);
                }
                using (SolidBrush dot = new SolidBrush(t.Dots[0]))
                using (SolidBrush dot2 = new SolidBrush(t.Dots[2]))
                {
                    g.FillEllipse(dot, 4, 6, 4, 4);
                    g.FillEllipse(dot2, 8, 6, 4, 4);
                }
            }
            _menuIcons.Add(bmp);
            return bmp;
        }

        private void ShowThemeMenu()
        {
            if (_menu == null) BuildMenu();
            _prevForeground = NativeMethods.GetForegroundWindow();
            _menu.Show(Cursor.Position);
        }

        private void PositionAndDraw(bool force)
        {
            float closeExtra = GetCloseExtraWidth();
            int bodyW = (int)Math.Round(_contentW + closeExtra * _hoverT);
            int bodyH = _bodyH;

            if (!_posInitialized)
            {
                Screen scr = Screen.PrimaryScreen;
                Rectangle wa = scr.WorkingArea;
                _anchorRight = wa.Right - (int)Math.Round(12f * _scale);
                _anchorTop = wa.Top + (int)Math.Round(48f * _scale);
                if (_anchorTop + bodyH > wa.Bottom) _anchorTop = wa.Bottom - bodyH - 8;
                ClampAnchorsToVisibleScreen();
                _posInitialized = true;
            }

            Rectangle newBody = new Rectangle(_anchorRight - bodyW, _anchorTop, bodyW, bodyH);
            Rectangle newWin = new Rectangle(newBody.Left - _shadowMargin, newBody.Top - _shadowMargin,
                bodyW + _shadowMargin * 2, bodyH + _shadowMargin * 2);

            bool geomChanged = newWin != _windowRect || newBody != _bodyRect;
            _bodyRect = newBody;
            _windowRect = newWin;

            if (!force && !geomChanged) return;

            using (Bitmap bmp = RenderBitmap(_windowRect.Width, _windowRect.Height))
            {
                LayeredRenderer.Present(this.Handle, _windowRect.X, _windowRect.Y, bmp);
            }
        }

        private static GraphicsPath CapsulePath(float x, float y, float w, float h)
        {
            GraphicsPath p = new GraphicsPath();
            float d = h;
            p.AddArc(x, y, d, d, 90f, 180f);
            p.AddArc(x + w - d, y, d, d, 270f, 180f);
            p.CloseFigure();
            return p;
        }

        private Bitmap RenderBitmap(int W, int H)
        {
            ThemeStyle th = CurrentTheme;
            Bitmap bmp = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(0, 0, 0, 0));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingMode = CompositingMode.SourceOver;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                float m = _shadowMargin;
                float bodyX = m, bodyY = m, bodyW = W - 2 * m, bodyH = H - 2 * m;
                float centerY = bodyY + bodyH * 0.5f;

                // Soft layered outer shadow (very light so it doesn't create a dark blob)
                for (int i = 7; i >= 1; i--)
                {
                    float spread = (m - 2f) * (i / 7.0f);
                    int alpha = th.Key == "glacier" ? (8 + (7 - i) / 2) : (5 + (7 - i) / 3);
                    using (GraphicsPath sp = CapsulePath(bodyX - spread, bodyY - spread + 1.2f * _scale, bodyW + spread * 2, bodyH + spread * 2))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
                    {
                        g.FillPath(sb, sp);
                    }
                }

                int bodyAlpha = (int)Math.Round(th.BgAlphaIdle + (th.BgAlphaHover - th.BgAlphaIdle) * _hoverT);
                Color topCol = Color.FromArgb(bodyAlpha, th.BgTopRgb);
                Color botCol = Color.FromArgb(bodyAlpha, th.BgBottomRgb);
                using (GraphicsPath bodyPath = CapsulePath(bodyX, bodyY, bodyW, bodyH))
                {
                    RectangleF gradRect = new RectangleF(bodyX, bodyY, bodyW, bodyH);
                    using (LinearGradientBrush lgb = new LinearGradientBrush(gradRect, topCol, botCol, LinearGradientMode.Vertical))
                    {
                        g.FillPath(lgb, bodyPath);
                    }

                    int borderA = (int)Math.Round(th.BorderAlphaIdle + (th.BorderAlphaHover - th.BorderAlphaIdle) * _hoverT);
                    float penW = th.HasBorderGradient ? Math.Max(1.2f, 1.1f * _scale) : Math.Max(1f, 0.9f * _scale);
                    if (th.HasBorderGradient)
                    {
                        using (LinearGradientBrush bb = new LinearGradientBrush(
                            new PointF(bodyX, bodyY), new PointF(bodyX + bodyW, bodyY),
                            Color.FromArgb(borderA, th.BorderColor1), Color.FromArgb(borderA, th.BorderColor2)))
                        using (Pen pen = new Pen(bb, penW))
                        {
                            g.DrawPath(pen, bodyPath);
                        }
                    }
                    else
                    {
                        using (Pen pen = new Pen(Color.FromArgb(borderA, th.BorderColor1), penW))
                        {
                            g.DrawPath(pen, bodyPath);
                        }
                    }
                }

                float x = bodyX + PadX;
                float sideGap = SideGap;

                DrawSegment(g, ref x, centerY, "CPU", _cpuText, "%", th.Dots[0], th.Labels[0], th.ValueColor, th.UnitColor);
                DrawDivider(g, x + sideGap, centerY);
                x = x + sideGap * 2f;
                DrawSegment(g, ref x, centerY, "MEM", _memText, "%", th.Dots[1], th.Labels[1], th.ValueColor, th.UnitColor);
                DrawDivider(g, x + sideGap, centerY);
                x = x + sideGap * 2f;
                DrawSegment(g, ref x, centerY, "GPU", _gpuText, "%", th.Dots[2], th.Labels[2], th.ValueColor, th.UnitColor);
                DrawDivider(g, x + sideGap, centerY);
                x = x + sideGap * 2f;
                DrawSegment(g, ref x, centerY, "FPS", _fpsText, "", th.Dots[3], th.Labels[3], th.ValueColor, th.UnitColor);

                // Close button rides rigidly with the segment group so it never overlaps text
                if (_hoverT > 0.01)
                {
                    Point ccScreen = GetCloseCenterScreen();
                    float cx = ccScreen.X - _windowRect.X;
                    float cy = ccScreen.Y - _windowRect.Y;
                    _closeCenterLocalX = cx;
                    _closeCenterLocalY = cy;

                    bool hoverOverBtn = IsInsideClose(Cursor.Position);

                    int fadeA = (int)Math.Round(255 * Math.Min(1.0, _hoverT * 1.35));
                    float r = _closeRadius;

                    Color circleFill = hoverOverBtn
                        ? Color.FromArgb((int)(fadeA * 0.92), 239, 68, 68)
                        : Color.FromArgb(ScaleAlpha(th.CloseIdleFillAlpha, fadeA), th.CloseIdleFillRgb);
                    Color circleBorder = hoverOverBtn
                        ? Color.FromArgb((int)(fadeA * 0.95), 248, 113, 113)
                        : Color.FromArgb(ScaleAlpha(th.CloseIdleBorderAlpha, fadeA), th.CloseIdleBorderRgb);

                    using (SolidBrush cb = new SolidBrush(circleFill))
                    using (Pen cp = new Pen(circleBorder, Math.Max(1f, 0.8f * _scale)))
                    {
                        g.FillEllipse(cb, cx - r, cy - r, r * 2, r * 2);
                        g.DrawEllipse(cp, cx - r, cy - r, r * 2, r * 2);
                    }

                    Color crossCol = hoverOverBtn
                        ? Color.FromArgb(fadeA, 255, 255, 255)
                        : Color.FromArgb(fadeA, th.CloseIdleCrossRgb);
                    using (SolidBrush xb = new SolidBrush(crossCol))
                    using (StringFormat cf = new StringFormat(StringFormat.GenericTypographic))
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        RectangleF cr = new RectangleF(cx - r, cy - r - 0.4f * _scale, r * 2, r * 2);
                        g.DrawString("×", _fontClose, xb, cr, cf);
                    }
                }
            }
            return bmp;
        }

        private static int ScaleAlpha(int baseAlpha, int fadeA)
        {
            int a = baseAlpha * fadeA / 255;
            return Math.Min(255, Math.Max(0, a));
        }

        private void DrawSegment(Graphics g, ref float x, float centerY, string label, string val, string unit, Color dotCol, Color labelCol, Color valCol, Color unitCol)
        {
            ThemeStyle th = CurrentTheme;
            float dotR = 2.5f * _scale;
            float dotD = dotR * 2f;
            float cy = centerY;

            // subtle glow halo + solid dot
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(th.DotGlowAlpha, dotCol)))
            {
                float gr = dotR * 2.1f;
                g.FillEllipse(glow, x + dotR - gr, cy - gr, gr * 2, gr * 2);
            }
            using (SolidBrush db = new SolidBrush(dotCol))
            {
                g.FillEllipse(db, x, cy - dotR, dotD, dotD);
            }
            x += dotD + 4.2f * _scale;

            SizeF lblSz = _measureG.MeasureString(label, _fontLabel, new PointF(0, 0), _tightFmt);
            SizeF valSz = _measureG.MeasureString(val, _fontValue, new PointF(0, 0), _tightFmt);
            float valBoxW = Math.Max(valSz.Width, MinValBoxWidth());

            float lblY = cy - lblSz.Height * 0.5f + 0.6f * _scale;
            float valY = cy - valSz.Height * 0.5f;

            using (SolidBrush lb = new SolidBrush(labelCol))
            using (SolidBrush vb = new SolidBrush(valCol))
            using (SolidBrush ub = new SolidBrush(unitCol))
            {
                g.DrawString(label, _fontLabel, lb, x, lblY, _tightFmt);
                x += lblSz.Width + 4.0f * _scale;

                // Center value inside fixed minimum 2-digit box to eliminate jitter
                float valDrawX = x + (valBoxW - valSz.Width) * 0.5f;
                g.DrawString(val, _fontValue, vb, valDrawX, valY, _tightFmt);
                x += valBoxW;
                if (!string.IsNullOrEmpty(unit))
                {
                    SizeF uSz = _measureG.MeasureString(unit, _fontUnit, new PointF(0, 0), _tightFmt);
                    float unitY = cy - uSz.Height * 0.5f + 1.4f * _scale;
                    g.DrawString(unit, _fontUnit, ub, x + 1.2f * _scale, unitY, _tightFmt);
                    x += 1.2f * _scale + uSz.Width;
                }
            }
        }

        private void DrawDivider(Graphics g, float x, float centerY)
        {
            ThemeStyle th = CurrentTheme;
            float half = 4.5f * _scale;
            using (Pen p = new Pen(Color.FromArgb(th.DividerAlpha, th.DividerRgb), Math.Max(1f, 0.75f * _scale)))
            {
                g.DrawLine(p, x, centerY - half, x, centerY + half);
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_MOUSEACTIVATE)
            {
                m.Result = (IntPtr)NativeMethods.MA_NOACTIVATE;
                return;
            }
            if (m.Msg == NativeMethods.WM_SETCURSOR)
            {
                if (_dragging || this.Cursor == Cursors.Hand || this.Cursor == Cursors.SizeAll)
                {
                    Cursor.Current = this.Cursor;
                    m.Result = (IntPtr)1;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_NCHITTEST)
            {
                Point sp = Cursor.Position;
                if (_dragging || IsInsideClose(sp) || _bodyRect.Contains(sp))
                {
                    m.Result = (IntPtr)NativeMethods.HTCLIENT;
                }
                else
                {
                    // Outside the visible capsule (shadow margin etc.) is fully click-through
                    m.Result = (IntPtr)NativeMethods.HTTRANSPARENT;
                }
                return;
            }
            if (m.Msg == NativeMethods.WM_MOUSEWHEEL)
            {
                Point sp = Cursor.Position;
                if (_bodyRect.Contains(sp) || IsInsideClose(sp))
                {
                    int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
                    _wheelAccum += delta;
                    while (_wheelAccum >= 120)
                    {
                        _wheelAccum -= 120;
                        CycleTheme(1);
                    }
                    while (_wheelAccum <= -120)
                    {
                        _wheelAccum += 120;
                        CycleTheme(-1);
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_RBUTTONUP)
            {
                Point sp = Cursor.Position;
                if (_bodyRect.Contains(sp))
                {
                    _dragging = false;
                    _pressOnClose = false;
                    NativeMethods.ReleaseCapture();
                    ShowThemeMenu();
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_LBUTTONDOWN)
            {
                Point sp = Cursor.Position;
                if (IsInsideClose(sp))
                {
                    _pressOnClose = true;
                    _dragging = false;
                    NativeMethods.SetCapture(this.Handle);
                    m.Result = IntPtr.Zero;
                    return;
                }
                if (_bodyRect.Contains(sp))
                {
                    _pressOnClose = false;
                    _dragging = true;
                    _dragStartCursor = sp;
                    _dragStartAnchorRight = _anchorRight;
                    _dragStartAnchorTop = _anchorTop;
                    _hoverT = 1.0;
                    _hoverTarget = true;
                    this.Cursor = Cursors.SizeAll;
                    NativeMethods.SetCapture(this.Handle);
                    PositionAndDraw(true);
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_MOUSEMOVE)
            {
                if (_dragging)
                {
                    Point sp = Cursor.Position;
                    _anchorRight = _dragStartAnchorRight + (sp.X - _dragStartCursor.X);
                    _anchorTop = _dragStartAnchorTop + (sp.Y - _dragStartCursor.Y);
                    ClampAnchorsToVisibleScreen();
                    PositionAndDraw(true);
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_LBUTTONUP)
            {
                if (_dragging)
                {
                    Point sp = Cursor.Position;
                    _anchorRight = _dragStartAnchorRight + (sp.X - _dragStartCursor.X);
                    _anchorTop = _dragStartAnchorTop + (sp.Y - _dragStartCursor.Y);
                    ClampAnchorsToVisibleScreen();
                    _dragging = false;
                    NativeMethods.ReleaseCapture();
                    SavePosition();
                    this.Cursor = IsInsideClose(sp) ? Cursors.Hand : Cursors.SizeAll;
                    PositionAndDraw(true);
                    m.Result = IntPtr.Zero;
                    return;
                }
                if (_pressOnClose)
                {
                    _pressOnClose = false;
                    NativeMethods.ReleaseCapture();
                    if (IsInsideClose(Cursor.Position))
                    {
                        this.Close();
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            if (m.Msg == NativeMethods.WM_CAPTURECHANGED)
            {
                if (_dragging)
                {
                    _dragging = false;
                    SavePosition();
                }
                _pressOnClose = false;
            }
            if (m.Msg == NativeMethods.WM_DPICHANGED || m.Msg == NativeMethods.WM_DISPLAYCHANGE)
            {
                InitializeScaleAndFonts();
                SyncTextFields();
                RecomputeMetrics();
                if (_posInitialized) ClampAnchorsToVisibleScreen();
                if (this.IsHandleCreated)
                {
                    PositionAndDraw(true);
                }
            }
            base.WndProc(ref m);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _sampleTimer.Stop();
                _hoverTimer.Stop();
                _sampleTimer.Dispose();
                _hoverTimer.Dispose();
                if (_menu != null) _menu.Dispose();
                foreach (Image im in _menuIcons) im.Dispose();
                _menuIcons.Clear();
                if (_menuFont != null) _menuFont.Dispose();
                if (_menuHeaderFont != null) _menuHeaderFont.Dispose();
                _fpsMon.Dispose();
                _gpuMon.Dispose();
                if (_fontLabel != null) _fontLabel.Dispose();
                if (_fontValue != null) _fontValue.Dispose();
                if (_fontUnit != null) _fontUnit.Dispose();
                if (_fontClose != null) _fontClose.Dispose();
                if (_measureG != null) _measureG.Dispose();
                if (_measureBmp != null) _measureBmp.Dispose();
                if (_tightFmt != null) _tightFmt.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
