using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using System.Windows.Input;
using System.Windows.Media;

namespace DemoDeck.ViewModels.Sections
{
    public class ImageContentViewModel : SectionContentViewModel
    {
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;

        public override SectionType Type => SectionType.Image;

        public string File
        {
            get => Get(string.Empty);
            set
            {
                Set(value);
                Source = ImageHelper.Load(_deckFileService.GetFullPath(value));
                OnPropertyChanged(nameof(HasFailed));
            }
        }

        public ImageSource? Source
        {
            get => Get<ImageSource?>(null);
            private set => Set(value);
        }

        public bool HasFailed => File.Length > 0 && Source == null;

        public bool Fill
        {
            get => Get(false);
            set => Set(value);
        }

        public ICommand ChooseFile => new RelayCommand(async () => await ChooseFileAsync());

        public ImageContentViewModel(ImageSection section, IDeckFileService deckFileService, IDialogService dialogService)
        {
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            File = section.File;
            Fill = section.Fill;
        }

        public override Section ToModel()
        {
            return new ImageSection { File = File, Fill = Fill };
        }

        public async Task ChooseFileAsync()
        {
            File = await PickMediaAsync(Strings.ImageFilter, _dialogService, _deckFileService) ?? File;
        }
    }
}
