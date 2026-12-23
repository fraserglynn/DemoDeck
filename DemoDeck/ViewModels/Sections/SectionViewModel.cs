using DemoDeck.Models;

namespace DemoDeck.ViewModels.Sections
{
    public abstract class SectionViewModel : BaseViewModel
    {
        public SplitSectionViewModel? Parent { get; set; }

        public abstract Section ToModel();
        public abstract IEnumerable<ContentSectionViewModel> GetContentSections();
    }
}
