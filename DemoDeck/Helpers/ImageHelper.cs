using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemoDeck.Helpers
{
    public static class ImageHelper
    {
        public static ImageSource? Load(string? path)
        {
            return Load(path, DisplayHelper.GetSize());
        }

        // Large photos take a lot of memory, so they're loaded no bigger than the display can show.
        public static ImageSource? Load(string? path, Size displaySize)
        {
            if (path == null || File.Exists(path) == false)
            {
                return null;
            }

            try
            {
                using (FileStream stream = File.OpenRead(path))
                {
                    BitmapFrame original = BitmapDecoder.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).Frames[0];
                    int width = GetWidth(original.PixelWidth, original.PixelHeight, displaySize);
                    stream.Position = 0;

                    BitmapSource image = width < original.PixelWidth ? LoadSmaller(stream, width, original) : LoadPixels(stream, 0);
                    image.Freeze();
                    return image;
                }
            }
            catch (Exception exception) when (exception is NotSupportedException or IOException or FormatException or ArgumentException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private static BitmapImage LoadPixels(Stream stream, int width)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.DecodePixelWidth = width;
            image.EndInit();
            return image;
        }

        // Fewer pixels at the same DPI would also be a smaller picture, so the DPI is reduced to match.
        private static BitmapSource LoadSmaller(Stream stream, int width, BitmapFrame original)
        {
            BitmapImage image = LoadPixels(stream, width);
            double scale = (double)image.PixelWidth / original.PixelWidth;
            int stride = (image.PixelWidth * image.Format.BitsPerPixel + 7) / 8;
            byte[] pixels = new byte[stride * image.PixelHeight];
            image.CopyPixels(pixels, stride, 0);
            return BitmapSource.Create(image.PixelWidth, image.PixelHeight, original.DpiX * scale, original.DpiY * scale, image.Format, image.Palette, pixels, stride);
        }

        // Usually the width of the display. A wide panorama needs more, or it would be blurry when it fills a tall section.
        public static int GetWidth(int width, int height, Size displaySize)
        {
            double scale = Math.Max(displaySize.Width / width, displaySize.Height / height);
            return scale < 1 ? (int)Math.Ceiling(width * scale) : width;
        }
    }
}
