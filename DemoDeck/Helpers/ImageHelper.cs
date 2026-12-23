using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemoDeck.Helpers
{
    public static class ImageHelper
    {
        public static ImageSource? Load(string? path)
        {
            if (path == null || File.Exists(path) == false)
            {
                return null;
            }

            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(path);
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch (Exception exception) when (exception is NotSupportedException or IOException or FormatException or ArgumentException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
