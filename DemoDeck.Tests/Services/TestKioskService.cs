using DemoDeck.Services;
using System.Windows;

namespace DemoDeck.Tests.Services
{
    public class TestKioskService : IKioskService
    {
        public event EventHandler<KioskShortcut>? ShortcutPressed;

        public bool IsLocked { get; private set; }

        public void Attach(Window window)
        {
        }

        public void Lock()
        {
            IsLocked = true;
        }

        public void Unlock()
        {
            IsLocked = false;
        }

        public void Press(KioskShortcut shortcut)
        {
            ShortcutPressed?.Invoke(this, shortcut);
        }
    }
}
