using System.Windows;

namespace DemoDeck.Services
{
    /// <summary>
    /// Locks the screen to the app and listens for the staff shortcuts.
    /// </summary>
    public interface IKioskService
    {
        event EventHandler<KioskShortcut>? ShortcutPressed;

        /// <summary>
        /// Starts controlling a window.
        /// </summary>
        void Attach(Window window);

        /// <summary>
        /// Keeps the app on top and blocks the keys that leave it.
        /// </summary>
        void Lock();

        /// <summary>
        /// Lets people switch to other apps.
        /// </summary>
        void Unlock();
    }
}
