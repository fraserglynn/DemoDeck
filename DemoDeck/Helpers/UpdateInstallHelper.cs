using System.Diagnostics;
using System.IO;

namespace DemoDeck.Helpers
{
    public static class UpdateInstallHelper
    {
        private const string InstallArgument = "--install-update";
        private const int ExitTimeout = 10000;

        public static string GetDownloadPath(string exePath) => Path.ChangeExtension(exePath, ".update.zip");
        public static string GetUpdatePath(string exePath) => Path.ChangeExtension(exePath, ".update.exe");
        public static string GetStagedPath(string exePath) => Path.ChangeExtension(exePath, ".new.exe");
        public static string GetPreviousPath(string exePath) => Path.ChangeExtension(exePath, ".old.exe");

        public static bool IsInstall(string[] args)
        {
            return args.Length == 3 && args[0] == InstallArgument && int.TryParse(args[1], out _);
        }

        // The new version swaps itself in, because a single-file app can't keep running once its own exe has been replaced.
        public static void StartInstall(string exePath)
        {
            Process.Start(GetUpdatePath(exePath), new string[] { InstallArgument, Environment.ProcessId.ToString(), exePath }).Dispose();
        }

        public static void Install(string[] args, string updatePath)
        {
            WaitForExit(int.Parse(args[1]));
            Replace(args[2], updatePath);
        }

        public static void Replace(string exePath, string updatePath)
        {
            string stagedPath = GetStagedPath(exePath);
            string previousPath = GetPreviousPath(exePath);

            File.Copy(updatePath, stagedPath, true);
            RetryHelper.Run(() => File.Move(exePath, previousPath, true));
            try
            {
                RetryHelper.Run(() => File.Move(stagedPath, exePath));
            }
            catch
            {
                File.Move(previousPath, exePath, true);
                throw;
            }
        }

        public static void CleanUp(string exePath)
        {
            string[] leftovers = { GetDownloadPath(exePath), GetUpdatePath(exePath), GetStagedPath(exePath), GetPreviousPath(exePath) };
            foreach (string path in leftovers.Where(File.Exists))
            {
                try
                {
                    RetryHelper.Run(() => File.Delete(path));
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // Tried again the next time DemoDeck starts.
                }
            }
        }

        private static void WaitForExit(int processId)
        {
            try
            {
                using (Process process = Process.GetProcessById(processId))
                {
                    process.WaitForExit(ExitTimeout);
                }
            }
            catch (ArgumentException)
            {
                // It has already closed.
            }
        }
    }
}
