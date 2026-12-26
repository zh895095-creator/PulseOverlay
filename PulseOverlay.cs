using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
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
        public const int WM_MOUSEMOVE = 0x0200;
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

    public sealed class OverlayForm : Form
    {
        private const int TimerSampleMs = 500;
        private const int TimerHoverMs = 25;
        private const double HoverSpeed = 11.5; // exponential approach per second

        private readonly CpuMemorySampler _sys = new CpuMemorySampler();
        private readonly ScreenFpsMonitor _fpsMon = new ScreenFpsMonitor();
        private readonly System.Windows.Forms.Timer _sampleTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer _hoverTimer = new System.Windows.Forms.Timer();

        private FontFamily _semiboldFamily;
        private FontFamily _regularFamily;
        private Font _fontLabel, _fontValue, _fontUnit, _fontClose;
        private Bitmap _measureBmp;
        private Graphics _measureG;
        private StringFormat _tightFmt;

        private float _scale = 1f;
        private int _contentW = 420; // natural body width without hover close slot (physical px)
        private int _bodyH = 54;
        private int _shadowMargin = 12;
        private double _hoverT = 0.0;
        private bool _hoverTarget = false;

        private int _cpu = 0, _mem = 0, _fps = 60;
        private string _cpuText = "0", _memText = "0", _fpsText = "60";

        private Rectangle _windowRect = Rectangle.Empty; // includes shadow margin
        private Rectangle _bodyRect = Rectangle.Empty;   // capsule visible body
        private float _closeCenterLocalX, _closeCenterLocalY, _closeRadius, _closeHitRadius;

        // Anchor: screen X of capsule right edge (stays fixed while hover expands leftwards) and top edge
        private int _anchorRight, _anchorTop;
        private bool _posInitialized = false;
        private float _groupW = 300f; // exact sum of segments + dividers (physical px)

        private bool _dragging = false;
        private bool _pressOnClose = false;
        private Point _dragStartCursor;
        private int _dragStartAnchorRight, _dragStartAnchorTop;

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
            RecomputeMetrics();

            // Prime initial display values with a real short CPU sample interval
            Thread.Sleep(220);
            _cpu = _sys.SampleCpuPercent();
            _mem = _sys.SampleMemoryPercent();
            _fps = (int)Math.Round(_fpsMon.Fps);
            SyncTextFields();
            RecomputeMetrics();
            LoadSavedPosition();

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

            // Explicit pixel sizes (match 2x DPI mockup: 16 / 25 / 17 / 23 px at scale=2)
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

        private float SegmentWidth(string label, string val, string unit)
        {
            float dotD = 5.0f * _scale;
            float dotGap = 4.2f * _scale;
            float lblValGap = 4.0f * _scale;
            float w = dotD + dotGap + MeasureW(label, _fontLabel) + lblValGap + MeasureW(val, _fontValue);
            if (!string.IsNullOrEmpty(unit)) w += 1.0f * _scale + MeasureW(unit, _fontUnit);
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
            float w3 = SegmentWidth("FPS", _fpsText, "");
            float padX = 14f * _scale;
            float sideGap = 10f * _scale;
            _groupW = w1 + w2 + w3 + 4f * sideGap;
            _contentW = (int)Math.Ceiling(2f * padX + _groupW);
        }

        private void SyncTextFields()
        {
            _cpuText = _cpu.ToString();
            _memText = _mem.ToString();
            _fpsText = _fps.ToString();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InitializeScaleAndFonts();
            RecomputeMetrics();
            SyncTextFields();
            RecomputeMetrics();
            if (_posInitialized) ClampAnchorsToVisibleScreen();
            PositionAndDraw(true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            InitializeScaleAndFonts();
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
            int fps = Math.Max(0, (int)Math.Round(_fpsMon.Fps));
            bool changed = cpu != _cpu || mem != _mem || fps != _fps;
            _cpu = cpu; _mem = mem; _fps = fps;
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
            float padX = 14f * _scale;
            float gapC = 10f * _scale;
            float localX = _shadowMargin + padX + _groupW + gapC + _closeRadius;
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
            _hoverTarget = insideBody;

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
                if (parts.Length < 2) return;
                int r, t;
                if (int.TryParse(parts[0], out r) && int.TryParse(parts[1], out t))
                {
                    _anchorRight = r;
                    _anchorTop = t;
                    _posInitialized = true;
                    ClampAnchorsToVisibleScreen();
                }
            }
            catch { }
        }

        private void SavePosition()
        {
            try
            {
                string p = GetPositionFilePath();
                File.WriteAllText(p, _anchorRight.ToString() + "," + _anchorTop.ToString());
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
                    int alpha = 5 + (7 - i) / 3;
                    using (GraphicsPath sp = CapsulePath(bodyX - spread, bodyY - spread + 1.2f * _scale, bodyW + spread * 2, bodyH + spread * 2))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
                    {
                        g.FillPath(sb, sp);
                    }
                }

                int bodyAlpha = (int)Math.Round(216 + 20 * _hoverT);
                Color topCol = Color.FromArgb(bodyAlpha, 29, 33, 46);
                Color botCol = Color.FromArgb(bodyAlpha, 15, 17, 25);
                using (GraphicsPath bodyPath = CapsulePath(bodyX, bodyY, bodyW, bodyH))
                {
                    RectangleF gradRect = new RectangleF(bodyX, bodyY, bodyW, bodyH);
                    using (LinearGradientBrush lgb = new LinearGradientBrush(gradRect, topCol, botCol, LinearGradientMode.Vertical))
                    {
                        g.FillPath(lgb, bodyPath);
                    }

                    int borderA = (int)Math.Round(42 + 20 * _hoverT);
                    using (Pen pen = new Pen(Color.FromArgb(borderA, 255, 255, 255), Math.Max(1f, 0.9f * _scale)))
                    {
                        g.DrawPath(pen, bodyPath);
                    }
                }

                Color white = Color.FromArgb(242, 245, 250);
                Color muted = Color.FromArgb(156, 166, 186);
                Color mint = Color.FromArgb(94, 234, 212);
                Color violet = Color.FromArgb(167, 139, 250);
                Color sky = Color.FromArgb(56, 189, 248);

                float x = bodyX + 14f * _scale;
                float sideGap = 10f * _scale;

                DrawSegment(g, ref x, centerY, "CPU", _cpuText, "%", mint, white, muted);
                DrawDivider(g, x + sideGap, centerY);
                x = x + sideGap * 2f;
                DrawSegment(g, ref x, centerY, "MEM", _memText, "%", violet, white, muted);
                DrawDivider(g, x + sideGap, centerY);
                x = x + sideGap * 2f;
                DrawSegment(g, ref x, centerY, "FPS", _fpsText, "", sky, white, muted);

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
                        : Color.FromArgb((int)(fadeA * 0.13), 255, 255, 255);
                    Color circleBorder = hoverOverBtn
                        ? Color.FromArgb((int)(fadeA * 0.95), 248, 113, 113)
                        : Color.FromArgb((int)(fadeA * 0.24), 255, 255, 255);

                    using (SolidBrush cb = new SolidBrush(circleFill))
                    using (Pen cp = new Pen(circleBorder, Math.Max(1f, 0.8f * _scale)))
                    {
                        g.FillEllipse(cb, cx - r, cy - r, r * 2, r * 2);
                        g.DrawEllipse(cp, cx - r, cy - r, r * 2, r * 2);
                    }

                    Color crossCol = hoverOverBtn
                        ? Color.FromArgb(fadeA, 255, 255, 255)
                        : Color.FromArgb(fadeA, 226, 232, 240);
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

        private void DrawSegment(Graphics g, ref float x, float centerY, string label, string val, string unit, Color accent, Color white, Color muted)
        {
            float dotR = 2.5f * _scale;
            float dotD = dotR * 2f;
            float cy = centerY;

            // subtle glow halo + solid dot
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(42, accent)))
            {
                float gr = dotR * 2.1f;
                g.FillEllipse(glow, x + dotR - gr, cy - gr, gr * 2, gr * 2);
            }
            using (SolidBrush db = new SolidBrush(accent))
            {
                g.FillEllipse(db, x, cy - dotR, dotD, dotD);
            }
            x += dotD + 4.2f * _scale;

            SizeF lblSz = _measureG.MeasureString(label, _fontLabel, new PointF(0, 0), _tightFmt);
            SizeF valSz = _measureG.MeasureString(val, _fontValue, new PointF(0, 0), _tightFmt);

            float lblY = cy - lblSz.Height * 0.5f + 0.6f * _scale;
            float valY = cy - valSz.Height * 0.5f;

            using (SolidBrush lb = new SolidBrush(accent))
            using (SolidBrush vb = new SolidBrush(white))
            using (SolidBrush ub = new SolidBrush(muted))
            {
                g.DrawString(label, _fontLabel, lb, x, lblY, _tightFmt);
                x += lblSz.Width + 4.0f * _scale;

                g.DrawString(val, _fontValue, vb, x, valY, _tightFmt);
                x += valSz.Width;
                if (!string.IsNullOrEmpty(unit))
                {
                    SizeF uSz = _measureG.MeasureString(unit, _fontUnit, new PointF(0, 0), _tightFmt);
                    float unitY = cy - uSz.Height * 0.5f + 1.4f * _scale;
                    g.DrawString(unit, _fontUnit, ub, x + 1.0f * _scale, unitY, _tightFmt);
                    x += 1.0f * _scale + uSz.Width;
                }
            }
        }

        private void DrawDivider(Graphics g, float x, float centerY)
        {
            float half = 4.5f * _scale;
            using (Pen p = new Pen(Color.FromArgb(34, 255, 255, 255), Math.Max(1f, 0.75f * _scale)))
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
                _fpsMon.Dispose();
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
