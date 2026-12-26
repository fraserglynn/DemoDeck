using System.IO;

namespace DemoDeck.Services
{
    public class ErrorLogService : IErrorLogService
    {
        private const long MaximumSize = 1024 * 1024;

        private readonly string _path;

        public ErrorLogService(string path)
        {
            _path = path;
        }

        public void Write(Exception exception)
        {
            try
            {
                // Starting again when it's full stops an error that keeps happening from filling the disk.
                FileInfo file = new FileInfo(_path);
                if (file.Exists && file.Length > MaximumSize)
                {
                    file.Delete();
                }
                File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {exception}{Environment.NewLine}{Environment.NewLine}");
            }
            catch (Exception logException) when (logException is IOException or UnauthorizedAccessException)
            {
                // The app matters more than its log, so it carries on without it.
            }
        }
    }
}
