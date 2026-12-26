using DemoDeck.Models;
using DemoDeck.Resources;

namespace DemoDeck.Helpers
{
    public static class ScreenHelper
    {
        public static Screen Create(string title)
        {
            return new Screen { Id = IdHelper.Create(), Title = title };
        }

        public static string TidyTitle(string title)
        {
            string trimmed = title.Trim();
            return trimmed.Length > 0 ? trimmed : Strings.NewScreenTitle;
        }
    }
}
