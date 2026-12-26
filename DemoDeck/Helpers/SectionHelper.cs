using DemoDeck.Models;

namespace DemoDeck.Helpers
{
    public static class SectionHelper
    {
        public static IEnumerable<Section> GetAll(Section section)
        {
            if (section is SplitSection split)
            {
                return GetAll(split.First).Concat(GetAll(split.Second)).Append(split);
            }
            return new Section[] { section };
        }
    }
}
