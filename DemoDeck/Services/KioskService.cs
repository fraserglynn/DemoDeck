using DemoDeck.Helpers;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace DemoDeck.Services
{
    public class KioskService : IKioskService, IDisposable
    {
        private readonly KeyboardProc _keyboardProc;
        private Window? _window;
        private IntPtr _windowHandle;
        private Dispatcher? _hookDispatcher;
        private volatile bool _isLocked;
        private Key _heldShortcutKey;

        public event EventHandler<KioskShortcut>? ShortcutPressed;

        public KioskService()
        {
            // The hook only keeps a native pointer, so this field stops the delegate being garbage collected.
            _keyboardProc = OnKeyboard;
        }

        public void Attach(Window window)
        {
            _window = window;
            _windowHandle = new WindowInteropHelper(window).EnsureHandle();
            StartHook();
            DisableEdgeSwipes();
        }

        public void Lock()
        {
            SetLocked(true);
        }

        public void Unlock()
        {
            SetLocked(false);
        }

        public void Dispose()
        {
            _hookDispatcher?.InvokeShutdown();
            _hookDispatcher = null;
        }

        // Windows silently removes a hook that is slow to answer, so it gets a thread that nothing else can hold up.
        private void StartHook()
        {
            TaskCompletionSource started = new TaskCompletionSource();
            Thread thread = new Thread(() => RunHook(started)) { IsBackground = true };
            thread.Start();
            started.Task.GetAwaiter().GetResult();
        }

        private void RunHook(TaskCompletionSource started)
        {
            IntPtr hook = SetWindowsHookEx(WH_KEYBOARD_LL, _keyboardProc, GetModuleHandle(null), 0);
            if (hook == IntPtr.Zero)
            {
                started.SetException(new Win32Exception());
                return;
            }

            _hookDispatcher = Dispatcher.CurrentDispatcher;
            started.SetResult();
            Dispatcher.Run();
            UnhookWindowsHookEx(hook);
        }

        private void SetLocked(bool isLocked)
        {
            _isLocked = isLocked;
            if (_window != null)
            {
                _window.Topmost = isLocked;
            }
        }

        private IntPtr OnKeyboard(int code, IntPtr message, IntPtr data)
        {
            if (code >= 0 && IsAppInForeground())
            {
                KeyboardData keyboardData = Marshal.PtrToStructure<KeyboardData>(data);
                Key key = KeyInterop.KeyFromVirtualKey(keyboardData.VirtualKey);
                bool isKeyDown = message == WM_KEYDOWN || message == WM_SYSKEYDOWN;

                if (isKeyDown && OnKeyDown(key, (keyboardData.Flags & LLKHF_ALTDOWN) != 0))
                {
                    return 1;
                }
                if (isKeyDown == false && key == _heldShortcutKey)
                {
                    _heldShortcutKey = Key.None;
                }
            }
            return CallNextHookEx(IntPtr.Zero, code, message, data);
        }

        private bool OnKeyDown(Key key, bool isAltDown)
        {
            bool isCtrlDown = IsKeyDown(VK_CONTROL);
            KioskShortcut? shortcut = KioskKeyHelper.GetShortcut(key, isCtrlDown, IsKeyDown(VK_SHIFT));

            // The window is disabled while a dialog is open, and shortcuts should wait until it closes.
            if (shortcut != null && IsWindowEnabled(_windowHandle))
            {
                if (key != _heldShortcutKey)
                {
                    _heldShortcutKey = key;
                    _window?.Dispatcher.BeginInvoke(() => ShortcutPressed?.Invoke(this, shortcut.Value));
                }
                return true;
            }

            return _isLocked && KioskKeyHelper.IsBlocked(key, isAltDown, isCtrlDown);
        }

        private static bool IsAppInForeground()
        {
            GetWindowThreadProcessId(GetForegroundWindow(), out uint processId);
            return processId == Environment.ProcessId;
        }

        private static bool IsKeyDown(int virtualKey)
        {
            return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
        }

        private void DisableEdgeSwipes()
        {
            Guid storeId = typeof(IPropertyStore).GUID;
            if (SHGetPropertyStoreForWindow(_windowHandle, ref storeId, out IPropertyStore store) != 0)
            {
                return;
            }

            PropertyKey key = new PropertyKey { FormatId = new Guid("32CE38B2-2C9A-41B1-9BC5-B3784394AA44"), PropertyId = 2 };
            PropertyValue value = new PropertyValue { Type = VT_BOOL, Value = -1 };
            store.SetValue(ref key, ref value);
            Marshal.ReleaseComObject(store);
        }

        private delegate IntPtr KeyboardProc(int code, IntPtr message, IntPtr data);

        [StructLayout(LayoutKind.Sequential)]
        private struct KeyboardData
        {
            public int VirtualKey;
            public int ScanCode;
            public int Flags;
            public int Time;
            public IntPtr ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PropertyKey
        {
            public Guid FormatId;
            public int PropertyId;
        }

        [StructLayout(LayoutKind.Explicit, Size = 24)]
        private struct PropertyValue
        {
            [FieldOffset(0)]
            public ushort Type;
            [FieldOffset(8)]
            public short Value;
        }

        [ComImport]
        [Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyStore
        {
            void GetCount(out uint count);
            void GetAt(uint index, out PropertyKey key);
            void GetValue(ref PropertyKey key, out PropertyValue value);
            void SetValue(ref PropertyKey key, ref PropertyValue value);
            void Commit();
        }

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int LLKHF_ALTDOWN = 0x20;
        private const int VK_SHIFT = 0x10;
        private const int VK_CONTROL = 0x11;
        private const ushort VT_BOOL = 11;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int hookId, KeyboardProc callback, IntPtr module, uint threadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hook);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string? moduleName);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowEnabled(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        [DllImport("shell32.dll")]
        private static extern int SHGetPropertyStoreForWindow(IntPtr hWnd, ref Guid interfaceId, out IPropertyStore store);
    }
}
