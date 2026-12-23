using DemoDeck.Helpers;
using DemoDeck.Services;
using System.Windows.Input;

namespace DemoDeck.Tests.Helpers
{
    public class KioskKeyHelperTests
    {
        [Theory]
        [InlineData(Key.LWin, false, false, true)]
        [InlineData(Key.RWin, false, false, true)]
        [InlineData(Key.Tab, true, false, true)]
        [InlineData(Key.F4, true, false, true)]
        [InlineData(Key.Escape, true, false, true)]
        [InlineData(Key.Escape, false, true, true)]
        [InlineData(Key.Tab, false, false, false)]
        [InlineData(Key.F4, false, false, false)]
        [InlineData(Key.A, true, true, false)]
        public void IsBlocked_BlocksKeysThatLeaveTheApp(Key key, bool isAltDown, bool isCtrlDown, bool expected)
        {
            Assert.Equal(expected, KioskKeyHelper.IsBlocked(key, isAltDown, isCtrlDown));
        }

        [Theory]
        [InlineData(Key.E, true, true, KioskShortcut.Edit)]
        [InlineData(Key.S, true, true, KioskShortcut.Settings)]
        [InlineData(Key.Q, true, true, KioskShortcut.Exit)]
        [InlineData(Key.E, true, false, null)]
        [InlineData(Key.E, false, true, null)]
        [InlineData(Key.A, true, true, null)]
        public void GetShortcut_NeedsCtrlAndShift(Key key, bool isCtrlDown, bool isShiftDown, KioskShortcut? expected)
        {
            Assert.Equal(expected, KioskKeyHelper.GetShortcut(key, isCtrlDown, isShiftDown));
        }
    }
}
