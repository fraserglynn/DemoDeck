using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class UpdateViewModel : BaseViewModel
    {
        private readonly IUpdateService _updateService;
        private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();
        private AppUpdate? _update;
        private bool _isDownloaded;

        public event EventHandler? ReadyToInstall;

        public string Version => string.Format(Strings.UpdateVersion, _updateService.CurrentVersion);
        public string NewVersion => _update == null ? string.Empty : _update.Version;

        public string Status
        {
            get => Get(string.Empty);
            private set => Set(value);
        }

        public string Notes
        {
            get => Get(string.Empty);
            private set => Set(value);
        }

        public bool IsBusy
        {
            get => Get(false);
            private set
            {
                Set(value);
                OnPropertyChanged(nameof(CanStart));
            }
        }

        public bool IsUpdateAvailable
        {
            get => Get(false);
            private set
            {
                Set(value);
                OnPropertyChanged(nameof(IsCheckVisible));
            }
        }

        public bool CanStart => _updateService.CanUpdate && IsBusy == false;
        public bool IsCheckVisible => IsUpdateAvailable == false;

        public ICommand Check => new RelayCommand(async () => await CheckAsync());
        public ICommand Update => new RelayCommand(async () => await UpdateAsync());

        public UpdateViewModel(IUpdateService updateService)
        {
            _updateService = updateService;
            Status = updateService.CanUpdate ? string.Empty : Strings.UpdateDevelopmentBuild;
        }

        public async Task CheckAsync()
        {
            IsBusy = true;
            Status = Strings.UpdateChecking;
            try
            {
                _update = await _updateService.CheckAsync(_cancellation.Token);
                Status = _update == null ? Strings.UpdateNone : string.Format(Strings.UpdateAvailable, _update.Version);
                Notes = _update == null ? string.Empty : _update.Notes;
                IsUpdateAvailable = _update != null;
            }
            catch (Exception exception) when (exception is HttpRequestException or IOException or JsonException or OperationCanceledException)
            {
                Status = Strings.UpdateCheckFailed;
            }
            IsBusy = false;
        }

        public async Task UpdateAsync()
        {
            if (_update == null)
            {
                return;
            }

            IsBusy = true;
            if (_isDownloaded == false)
            {
                _isDownloaded = await DownloadAsync(_update);
            }
            IsBusy = false;

            if (_isDownloaded && _cancellation.IsCancellationRequested == false)
            {
                ReadyToInstall?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Cancel()
        {
            _cancellation.Cancel();
        }

        private async Task<bool> DownloadAsync(AppUpdate update)
        {
            Status = string.Format(Strings.UpdateDownloading, 0);
            Progress<int> progress = new Progress<int>(ShowProgress);
            try
            {
                await _updateService.DownloadAsync(update, progress, _cancellation.Token);
                Status = string.Format(Strings.UpdateReady, update.Version);
                return true;
            }
            catch (InvalidDataException)
            {
                Status = Strings.UpdateDamaged;
            }
            catch (UnauthorizedAccessException)
            {
                Status = Strings.UpdateFolderReadOnly;
            }
            catch (Exception exception) when (exception is HttpRequestException or IOException or OperationCanceledException)
            {
                Status = Strings.UpdateDownloadFailed;
            }
            return false;
        }

        private void ShowProgress(int percentage)
        {
            if (IsBusy)
            {
                Status = string.Format(Strings.UpdateDownloading, percentage);
            }
        }
    }
}
