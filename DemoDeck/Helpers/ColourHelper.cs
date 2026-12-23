using System.Windows.Media;

namespace DemoDeck.Helpers
{
    public static class ColourHelper
    {
        public static Color? Parse(string value)
        {
            if (value.StartsWith('#') == false)
            {
                return null;
            }

            try
            {
                return (Color)ColorConverter.ConvertFromString(value);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        public static SolidColorBrush CreateBrush(string value, string fallback)
        {
            Color colour = Parse(value) ?? Parse(fallback) ?? Colors.Transparent;
            SolidColorBrush brush = new SolidColorBrush(colour);
            brush.Freeze();
            return brush;
        }
    }
}
