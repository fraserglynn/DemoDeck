using System.Runtime.InteropServices;

namespace DemoDeck.Services
{
    public class SingleInstanceService : ISingleInstanceService, IDisposable
    {
        private const int CheckInterval = 100;

        private readonly string _name;
        private EventWaitHandle? _openedAgain;
        private RegisteredWaitHandle? _registration;

        public event EventHandler? OpenedAgain;

        public SingleInstanceService(string name)
        {
            _name = name;
        }

        public bool TryStart(int timeout)
        {
            for (int waited = 0; waited <= timeout; waited += CheckInterval)
            {
                try
                {
                    EventWaitHandle openedAgain = new EventWaitHandle(false, EventResetMode.AutoReset, _name, out bool isOnlyCopy);
                    if (isOnlyCopy)
                    {
                        _openedAgain = openedAgain;
                        _registration = ThreadPool.RegisterWaitForSingleObject(openedAgain, (_, _) => OpenedAgain?.Invoke(this, EventArgs.Empty), null, Timeout.Infinite, false);
                        return true;
                    }

                    if (waited == 0)
                    {
                        // Windows only lets the program that was just opened come to the front, unless it says otherwise.
                        AllowSetForegroundWindow(ASFW_ANY);
                        openedAgain.Set();
                    }
                    openedAgain.Dispose();
                }
                catch (UnauthorizedAccessException)
                {
                    // The other copy is running as an administrator, so it can't be told.
                }
                Thread.Sleep(CheckInterval);
            }
            return false;
        }

        public void Dispose()
        {
            _registration?.Unregister(null);
            _openedAgain?.Dispose();
        }

        private const int ASFW_ANY = -1;

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int processId);
    }
}
