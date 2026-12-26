using DemoDeck.Helpers;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemoDeck.Tests.Helpers
{
    public class ImageHelperTests : IDisposable
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"DemoDeck.Tests.{Guid.NewGuid():N}.png");

        public void Dispose()
        {
            File.Delete(_path);
        }

        [Theory]
        [InlineData(6000, 4000, 1920, 1200, 1920)]
        [InlineData(6000, 4000, 3840, 2160, 3840)]
        [InlineData(6000, 4000, 1080, 1920, 2880)]
        [InlineData(4000, 6000, 1920, 1200, 1920)]
        [InlineData(9000, 2000, 1920, 1200, 5400)]
        [InlineData(800, 600, 1920, 1200, 800)]
        public void GetWidth_FitsTheDisplay(int width, int height, int displayWidth, int displayHeight, int expected)
        {
            Assert.Equal(expected, ImageHelper.GetWidth(width, height, new Size(displayWidth, displayHeight)));
        }

        [Theory]
        [InlineData(96)]
        [InlineData(300)]
        public void Load_UsesFewerPixelsForTheSameSizePicture(double dpi)
        {
            WriteImage(400, 200, dpi);

            BitmapSource small = Load(100, 50);
            BitmapSource full = Load(400, 200);

            Assert.Equal(100, small.PixelWidth);
            Assert.Equal(50, small.PixelHeight);
            Assert.Equal(400, full.PixelWidth);
            Assert.Equal(full.Width, small.Width, 0.5);
            Assert.Equal(full.Height, small.Height, 0.5);
        }

        [Fact]
        public void Load_ShowsAFileReplacedUnderTheSameName()
        {
            WriteImage(40, 20, 96);
            BitmapSource first = Load(1920, 1200);

            WriteImage(30, 30, 96);

            Assert.Equal(30, Load(1920, 1200).PixelWidth);
            Assert.Equal(40, first.PixelWidth);
        }

        private BitmapSource Load(int displayWidth, int displayHeight)
        {
            return Assert.IsAssignableFrom<BitmapSource>(ImageHelper.Load(_path, new Size(displayWidth, displayHeight)));
        }

        private void WriteImage(int width, int height, double dpi)
        {
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(width, height, dpi, dpi, PixelFormats.Bgr24, null, new byte[width * height * 3], width * 3)));
            using (FileStream stream = File.Create(_path))
            {
                encoder.Save(stream);
            }
        }
    }
}
