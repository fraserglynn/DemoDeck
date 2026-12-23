using DemoDeck.Models;

namespace DemoDeck.ViewModels.Sections
{
    public class EmptyContentViewModel : SectionContentViewModel
    {
        public override SectionType Type => SectionType.Empty;

        public override Section ToModel()
        {
            return new EmptySection();
        }
    }
}
