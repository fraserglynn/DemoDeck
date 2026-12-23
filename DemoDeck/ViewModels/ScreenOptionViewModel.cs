namespace DemoDeck.ViewModels
{
    public class ScreenOptionViewModel : BaseViewModel
    {
        public string Id { get; }

        public string Title
        {
            get => Get(string.Empty);
            set => Set(value);
        }

        public ScreenOptionViewModel(string id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}
