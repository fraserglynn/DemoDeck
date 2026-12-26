using DemoDeck.Models;
using DemoDeck.Services;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DemoDeck.Tests.Services
{
    public class UpdateServiceTests : IDisposable
    {
        private const string LatestReleaseUrl = "https://api.github.com/repos/fraserglynn/DemoDeck/releases/latest";
        private const string DownloadUrl = "https://example.com/DemoDeck.zip";

        private readonly string _folder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;
        private readonly TestHttpHandler _http = new TestHttpHandler();

        public void Dispose()
        {
            Directory.Delete(_folder, true);
        }

        [Theory]
        [InlineData("1.2.0", "v1.2.1", true)]
        [InlineData("1.9.0", "v1.10.0", true)]
        [InlineData("1.2.0", "v1.2.0", false)]
        [InlineData("1.2.0", "v1.2", false)]
        [InlineData("1.2.0", "v1.1.9", false)]
        [InlineData("1.2.0", "nightly", false)]
        public async Task Check_OnlyFindsNewerVersions(string current, string latest, bool isFound)
        {
            AddRelease(latest, "sha256:00", "DemoDeck.zip");

            AppUpdate? update = await CreateService(current).CheckAsync(CancellationToken.None);

            Assert.Equal(isFound, update != null);
        }

        [Fact]
        public async Task Check_IgnoresReleasesWithoutADownload()
        {
            AddRelease("v2.0.0", "sha256:00", "notes.txt");

            Assert.Null(await CreateService("1.0.0").CheckAsync(CancellationToken.None));
        }

        [Fact]
        public async Task Check_FailsWhenTheReleaseCannotBeRead()
        {
            await Assert.ThrowsAsync<HttpRequestException>(() => CreateService("1.0.0").CheckAsync(CancellationToken.None));
        }

        [Fact]
        public void DevelopmentBuilds_CannotUpdate()
        {
            Assert.False(CreateService("0.0.0-dev").CanUpdate);
            Assert.True(CreateService("0.0.1").CanUpdate);
        }

        [Fact]
        public async Task Download_UnpacksTheExe()
        {
            byte[] zip = CreateZip("DemoDeck.exe");
            _http.Responses[DownloadUrl] = zip;

            await DownloadAsync("sha256:" + Convert.ToHexStringLower(SHA256.HashData(zip)));

            Assert.Equal("new version", File.ReadAllText(Path.Combine(_folder, "DemoDeck.update.exe")));
            Assert.Single(Directory.GetFiles(_folder));
        }

        [Theory]
        [InlineData("sha256:00")]
        [InlineData("")]
        public async Task Download_RejectsAWrongOrMissingChecksum(string checksum)
        {
            _http.Responses[DownloadUrl] = CreateZip("DemoDeck.exe");

            await Assert.ThrowsAsync<InvalidDataException>(() => DownloadAsync(checksum));

            Assert.Empty(Directory.GetFiles(_folder));
        }

        [Fact]
        public async Task Download_RejectsAZipWithoutTheExe()
        {
            byte[] zip = CreateZip("Other.exe");
            _http.Responses[DownloadUrl] = zip;

            await Assert.ThrowsAsync<InvalidDataException>(() => DownloadAsync("sha256:" + Convert.ToHexString(SHA256.HashData(zip))));

            Assert.Empty(Directory.GetFiles(_folder));
        }

        private UpdateService CreateService(string version)
        {
            return new UpdateService(new HttpClient(_http), Path.Combine(_folder, "DemoDeck.exe"), version);
        }

        private Task DownloadAsync(string checksum)
        {
            AppUpdate update = new AppUpdate { DownloadUrl = DownloadUrl, Checksum = checksum };
            return CreateService("1.0.0").DownloadAsync(update, new Progress<int>(), CancellationToken.None);
        }

        private void AddRelease(string tag, string digest, string assetName)
        {
            object release = new { tag_name = tag, body = "## New", assets = new[] { new { name = assetName, digest = digest, browser_download_url = DownloadUrl } } };
            _http.Responses[LatestReleaseUrl] = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(release));
        }

        private static byte[] CreateZip(string fileName)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Create))
                using (StreamWriter writer = new StreamWriter(archive.CreateEntry(fileName).Open()))
                {
                    writer.Write("new version");
                }
                return stream.ToArray();
            }
        }
    }
}
