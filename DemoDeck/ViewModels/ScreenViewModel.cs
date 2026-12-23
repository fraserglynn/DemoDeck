using DemoDeck.ViewModels.Sections;

namespace DemoDeck.ViewModels
{
    public class ScreenViewModel : BaseViewModel
    {
        public string Id { get; }
        public SectionViewModel Root { get; }

        public bool IsActive
        {
            get => Get(false);
            set => Set(value);
        }

        public ScreenViewModel(string id, SectionViewModel root)
        {
            Id = id;
            Root = root;
        }
    }
}
