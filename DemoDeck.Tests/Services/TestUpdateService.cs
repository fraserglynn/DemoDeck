using DemoDeck.Models;
using DemoDeck.Services;

namespace DemoDeck.Tests.Services
{
    public class TestUpdateService : IUpdateService
    {
        public string CurrentVersion { get; set; } = "1.0.0";
        public bool CanUpdate { get; set; } = true;
        public AppUpdate? Update { get; set; }
        public Exception? Error { get; set; }
        public TaskCompletionSource? PendingDownload { get; set; }
        public int DownloadCount { get; private set; }
        public int InstallCount { get; private set; }

        public Task<AppUpdate?> CheckAsync(CancellationToken cancellationToken)
        {
            return Error == null ? Task.FromResult(Update) : Task.FromException<AppUpdate?>(Error);
        }

        public Task DownloadAsync(AppUpdate update, IProgress<int> progress, CancellationToken cancellationToken)
        {
            DownloadCount++;
            if (PendingDownload != null)
            {
                return PendingDownload.Task.WaitAsync(cancellationToken);
            }
            return Error == null ? Task.CompletedTask : Task.FromException(Error);
        }

        public void Install()
        {
            InstallCount++;
        }
    }
}
