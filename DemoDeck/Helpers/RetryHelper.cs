using System.IO;

namespace DemoDeck.Helpers
{
    public static class RetryHelper
    {
        private const int Attempts = 20;
        private const int Delay = 500;

        // Virus scanners and video players can hold on to a file for a moment after it's closed.
        public static void Run(Action action)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch (Exception exception) when (attempt < Attempts && (exception is IOException or UnauthorizedAccessException))
                {
                    Thread.Sleep(Delay);
                }
            }
        }
    }
}
