using DemoDeck.Helpers;
using DemoDeck.Models;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;

namespace DemoDeck.Services
{
    public class UpdateService : IUpdateService
    {
        private const string LatestReleaseUrl = "https://api.github.com/repos/fraserglynn/DemoDeck/releases/latest";
        private const string ExeName = "DemoDeck.exe";
        private const string ChecksumPrefix = "sha256:";

        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(30);

        private readonly HttpClient _httpClient;
        private readonly string _exePath;
        private readonly Version? _version;

        public string CurrentVersion { get; }
        public bool CanUpdate => _version != null;

        public UpdateService(HttpClient httpClient, string exePath, string currentVersion)
        {
            _httpClient = httpClient;
            _exePath = exePath;
            _version = VersionHelper.Parse(currentVersion);
            CurrentVersion = currentVersion;
        }

        public async Task<AppUpdate?> CheckAsync(CancellationToken cancellationToken)
        {
            using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseUrl))
            {
                timeout.CancelAfter(_timeout);
                request.Headers.Add("User-Agent", "DemoDeck");
                request.Headers.Add("Accept", "application/vnd.github+json");

                using (HttpResponseMessage response = await _httpClient.SendAsync(request, timeout.Token))
                {
                    response.EnsureSuccessStatusCode();
                    string json = await response.Content.ReadAsStringAsync(timeout.Token);
                    return FindUpdate(JsonHelper.Deserialize<GitHubRelease>(json));
                }
            }
        }

        public async Task DownloadAsync(AppUpdate update, IProgress<int> progress, CancellationToken cancellationToken)
        {
            string downloadPath = UpdateInstallHelper.GetDownloadPath(_exePath);
            try
            {
                await DownloadFileAsync(update.DownloadUrl, downloadPath, progress, cancellationToken);
                await Task.Run(() => Unpack(downloadPath, update.Checksum), cancellationToken);
            }
            finally
            {
                File.Delete(downloadPath);
            }
        }

        public void Install()
        {
            UpdateInstallHelper.StartInstall(_exePath);
        }

        private AppUpdate? FindUpdate(GitHubRelease release)
        {
            Version? version = VersionHelper.Parse(release.TagName);
            GitHubAsset? asset = release.Assets.FirstOrDefault(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
            if (version == null || version <= _version || asset == null)
            {
                return null;
            }

            return new AppUpdate
            {
                Version = version.ToString(),
                Notes = ReleaseNotesHelper.ToPlainText(release.Body),
                DownloadUrl = asset.DownloadUrl,
                Checksum = asset.Digest ?? string.Empty
            };
        }

        private async Task DownloadFileAsync(string url, string path, IProgress<int> progress, CancellationToken cancellationToken)
        {
            using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeout.CancelAfter(_timeout);
                using (HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, timeout.Token))
                {
                    response.EnsureSuccessStatusCode();
                    long? length = response.Content.Headers.ContentLength;

                    using (Stream source = await response.Content.ReadAsStreamAsync(timeout.Token))
                    using (FileStream target = File.Create(path))
                    {
                        byte[] buffer = new byte[81920];
                        int read;
                        while ((read = await source.ReadAsync(buffer, timeout.Token)) > 0)
                        {
                            await target.WriteAsync(buffer.AsMemory(0, read), timeout.Token);
                            if (length > 0)
                            {
                                progress.Report((int)(target.Length * 100 / length.Value));
                            }

                            // Only gives up when nothing arrives, so slow connections can still finish.
                            timeout.CancelAfter(_timeout);
                        }
                    }
                }
            }
        }

        private void Unpack(string downloadPath, string checksum)
        {
            using (FileStream stream = File.OpenRead(downloadPath))
            {
                string actual = ChecksumPrefix + Convert.ToHexString(SHA256.HashData(stream));
                if (actual.Equals(checksum, StringComparison.OrdinalIgnoreCase) == false)
                {
                    throw new InvalidDataException();
                }

                using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry entry = archive.GetEntry(ExeName) ?? throw new InvalidDataException();
                    entry.ExtractToFile(UpdateInstallHelper.GetUpdatePath(_exePath), true);
                }
            }
        }
    }
}
