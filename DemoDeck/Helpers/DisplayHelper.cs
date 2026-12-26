using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace DemoDeck.Helpers
{
    public static class DisplayHelper
    {
        // The size in pixels of the display that DemoDeck is on, or the main display if it isn't open yet.
        public static Size GetSize()
        {
            Window? window = Application.Current?.MainWindow;
            IntPtr windowHandle = window == null ? IntPtr.Zero : new WindowInteropHelper(window).Handle;

            MonitorInfo info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
            GetMonitorInfo(MonitorFromWindow(windowHandle, MONITOR_DEFAULTTOPRIMARY), ref info);
            return new Size(info.Monitor.Right - info.Monitor.Left, info.Monitor.Bottom - info.Monitor.Top);
        }

        private const uint MONITOR_DEFAULTTOPRIMARY = 1;

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorRect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int Size;
            public MonitorRect Monitor;
            public MonitorRect WorkArea;
            public uint Flags;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    }
}
