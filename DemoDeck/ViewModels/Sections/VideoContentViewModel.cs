using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using System.Windows.Input;

namespace DemoDeck.ViewModels.Sections
{
    public class VideoContentViewModel : SectionContentViewModel
    {
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;

        public override SectionType Type => SectionType.Video;

        public string File
        {
            get => Get(string.Empty);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(Source));
            }
        }

        public Uri? Source
        {
            get
            {
                string? path = _deckFileService.GetFullPath(File);
                return path == null ? null : new Uri(path);
            }
        }

        public bool AutoPlay
        {
            get => Get(false);
            set => Set(value);
        }

        public bool Loop
        {
            get => Get(false);
            set => Set(value);
        }

        public bool Muted
        {
            get => Get(false);
            set => Set(value);
        }

        public ICommand ChooseFile => new RelayCommand(async () => await ChooseFileAsync());

        public VideoContentViewModel(VideoSection section, IDeckFileService deckFileService, IDialogService dialogService)
        {
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            File = section.File;
            AutoPlay = section.AutoPlay;
            Loop = section.Loop;
            Muted = section.Muted;
        }

        public override Section ToModel()
        {
            return new VideoSection { File = File, AutoPlay = AutoPlay, Loop = Loop, Muted = Muted };
        }

        public async Task ChooseFileAsync()
        {
            File = await PickMediaAsync(Strings.VideoFilter, _dialogService, _deckFileService) ?? File;
        }
    }
}
