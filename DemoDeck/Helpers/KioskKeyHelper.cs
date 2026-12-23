using DemoDeck.Services;
using System.Windows.Input;

namespace DemoDeck.Helpers
{
    public static class KioskKeyHelper
    {
        public static bool IsBlocked(Key key, bool isAltDown, bool isCtrlDown)
        {
            switch (key)
            {
                case Key.LWin:
                case Key.RWin:
                    return true;
                case Key.Tab:
                case Key.F4:
                    return isAltDown;
                case Key.Escape:
                    return isAltDown || isCtrlDown;
                default:
                    return false;
            }
        }

        public static KioskShortcut? GetShortcut(Key key, bool isCtrlDown, bool isShiftDown)
        {
            if (isCtrlDown == false || isShiftDown == false)
            {
                return null;
            }

            switch (key)
            {
                case Key.E:
                    return KioskShortcut.Edit;
                case Key.S:
                    return KioskShortcut.Settings;
                case Key.Q:
                    return KioskShortcut.Exit;
                default:
                    return null;
            }
        }
    }
}
