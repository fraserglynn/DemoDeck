using DemoDeck.Models;

namespace DemoDeck.Services
{
    /// <summary>
    /// Finds, downloads and installs new versions of DemoDeck.
    /// </summary>
    public interface IUpdateService
    {
        /// <summary>
        /// The version that's running.
        /// </summary>
        string CurrentVersion { get; }

        /// <summary>
        /// Whether this copy can be updated, which development builds can't.
        /// </summary>
        bool CanUpdate { get; }

        /// <summary>
        /// Looks for a newer version, returning null if there isn't one.
        /// </summary>
        Task<AppUpdate?> CheckAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Downloads and checks an update, ready to be installed. Progress is a percentage.
        /// </summary>
        Task DownloadAsync(AppUpdate update, IProgress<int> progress, CancellationToken cancellationToken);

        /// <summary>
        /// Starts installing the downloaded update, which waits for DemoDeck to close.
        /// </summary>
        void Install();
    }
}
