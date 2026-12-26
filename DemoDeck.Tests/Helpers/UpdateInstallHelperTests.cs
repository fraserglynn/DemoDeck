using DemoDeck.Helpers;
using System.IO;

namespace DemoDeck.Tests.Helpers
{
    public class UpdateInstallHelperTests : IDisposable
    {
        private readonly string _folder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;
        private readonly string _exePath;
        private readonly string _updatePath;

        public UpdateInstallHelperTests()
        {
            _exePath = Path.Combine(_folder, "DemoDeck.exe");
            _updatePath = UpdateInstallHelper.GetUpdatePath(_exePath);
            File.WriteAllText(_exePath, "old version");
            File.WriteAllText(_updatePath, "new version");
        }

        public void Dispose()
        {
            Directory.Delete(_folder, true);
        }

        [Fact]
        public void Replace_KeepsThePreviousVersionUntilCleanUp()
        {
            UpdateInstallHelper.Replace(_exePath, _updatePath);

            Assert.Equal("new version", File.ReadAllText(_exePath));
            Assert.Equal("old version", File.ReadAllText(UpdateInstallHelper.GetPreviousPath(_exePath)));

            UpdateInstallHelper.CleanUp(_exePath);

            Assert.Equal(_exePath, Assert.Single(Directory.GetFiles(_folder)));
        }

        [Fact]
        public void Replace_LeavesTheAppAloneWhenTheUpdateIsMissing()
        {
            File.Delete(_updatePath);

            Assert.Throws<FileNotFoundException>(() => UpdateInstallHelper.Replace(_exePath, _updatePath));

            Assert.Equal("old version", File.ReadAllText(_exePath));
        }

        [Fact]
        public void Replace_WaitsForTheExeToBeReleased()
        {
            FileStream stream = File.Open(_exePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            Task release = Task.Delay(700).ContinueWith(_ => stream.Dispose());

            UpdateInstallHelper.Replace(_exePath, _updatePath);

            Assert.True(release.IsCompleted);
            Assert.Equal("new version", File.ReadAllText(_exePath));
        }

        [Fact]
        public void IsInstall_OnlyMatchesTheInstallArguments()
        {
            Assert.True(UpdateInstallHelper.IsInstall(new string[] { "--install-update", "12", _exePath }));
            Assert.False(UpdateInstallHelper.IsInstall(new string[] { "--install-update", "x", _exePath }));
            Assert.False(UpdateInstallHelper.IsInstall(Array.Empty<string>()));
        }
    }
}
