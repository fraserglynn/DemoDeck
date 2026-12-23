using DemoDeck.Models;

namespace DemoDeck.ViewModels.Sections
{
    public abstract class SectionContentViewModel : BaseViewModel
    {
        public abstract SectionType Type { get; }

        public abstract Section ToModel();
    }
}
