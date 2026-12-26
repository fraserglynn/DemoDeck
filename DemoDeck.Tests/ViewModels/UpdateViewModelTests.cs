using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Tests.Services;
using DemoDeck.ViewModels;
using System.IO;
using System.Net.Http;

namespace DemoDeck.Tests.ViewModels
{
    public class UpdateViewModelTests
    {
        private readonly TestUpdateService _service = new TestUpdateService();
        private int _installRequests;

        [Fact]
        public async Task Check_ShowsAnAvailableUpdate()
        {
            UpdateViewModel updates = CreateUpdates();
            Assert.True(updates.IsCheckVisible);

            await updates.CheckAsync();
            Assert.Equal(Strings.UpdateNone, updates.Status);
            Assert.False(updates.IsUpdateAvailable);

            _service.Update = new AppUpdate { Version = "1.1.0", Notes = "New things" };
            await updates.CheckAsync();
            Assert.True(updates.IsUpdateAvailable);
            Assert.False(updates.IsCheckVisible);
            Assert.Equal("New things", updates.Notes);
            Assert.Contains("1.1.0", updates.Status);
        }

        [Fact]
        public async Task Check_CanBeTriedAgainAfterFailing()
        {
            _service.Error = new HttpRequestException();
            UpdateViewModel updates = CreateUpdates();

            await updates.CheckAsync();

            Assert.Equal(Strings.UpdateCheckFailed, updates.Status);
            Assert.True(updates.CanStart);
        }

        [Fact]
        public async Task Update_OnlyDownloadsOnce()
        {
            UpdateViewModel updates = await CreateAvailableUpdate();

            await updates.UpdateAsync();
            await updates.UpdateAsync();

            Assert.Equal(1, _service.DownloadCount);
            Assert.Equal(2, _installRequests);
        }

        [Fact]
        public async Task Update_ExplainsWhatWentWrong()
        {
            UpdateViewModel updates = await CreateAvailableUpdate();

            await AssertFails(updates, new HttpRequestException(), Strings.UpdateDownloadFailed);
            await AssertFails(updates, new InvalidDataException(), Strings.UpdateDamaged);
            await AssertFails(updates, new UnauthorizedAccessException(), Strings.UpdateFolderReadOnly);
            Assert.Equal(0, _installRequests);
        }

        [Fact]
        public async Task Cancel_StopsTheDownload()
        {
            UpdateViewModel updates = await CreateAvailableUpdate();
            _service.PendingDownload = new TaskCompletionSource();

            Task update = updates.UpdateAsync();
            Assert.False(updates.CanStart);
            updates.Cancel();
            await update;

            Assert.Equal(0, _installRequests);
        }

        [Fact]
        public void DevelopmentBuilds_CannotCheck()
        {
            _service.CanUpdate = false;

            UpdateViewModel updates = CreateUpdates();

            Assert.False(updates.CanStart);
            Assert.Equal(Strings.UpdateDevelopmentBuild, updates.Status);
        }

        private async Task AssertFails(UpdateViewModel updates, Exception error, string status)
        {
            _service.Error = error;
            await updates.UpdateAsync();
            Assert.Equal(status, updates.Status);
            Assert.True(updates.CanStart);
        }

        private async Task<UpdateViewModel> CreateAvailableUpdate()
        {
            _service.Update = new AppUpdate { Version = "1.1.0" };
            UpdateViewModel updates = CreateUpdates();
            await updates.CheckAsync();
            return updates;
        }

        private UpdateViewModel CreateUpdates()
        {
            UpdateViewModel updates = new UpdateViewModel(_service);
            updates.ReadyToInstall += (_, _) => _installRequests++;
            return updates;
        }
    }
}
