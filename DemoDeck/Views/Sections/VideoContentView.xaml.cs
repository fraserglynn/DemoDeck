using DemoDeck.ViewModels.Sections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace DemoDeck.Views.Sections
{
    public partial class VideoContentView : UserControl
    {
        private bool _isPlaying;
        private bool _resumeWhenVisible;

        public VideoContentView()
        {
            InitializeComponent();
            IsVisibleChanged += VideoContentView_IsVisibleChanged;
            Unloaded += (_, _) => media.Close();
        }

        private void Play()
        {
            media.Play();
            _isPlaying = true;
        }

        private void Pause()
        {
            media.Pause();
            _isPlaying = false;
        }

        private void Media_TargetUpdated(object? sender, DataTransferEventArgs e)
        {
            message.Visibility = Visibility.Collapsed;
            Play();
        }

        private void Media_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (DataContext is VideoContentViewModel { AutoPlay: false })
            {
                Pause();
            }
            else if (IsVisible == false)
            {
                Pause();
                _resumeWhenVisible = true;
            }
        }

        private void Media_MediaEnded(object sender, RoutedEventArgs e)
        {
            media.Position = TimeSpan.Zero;
            if (DataContext is VideoContentViewModel { Loop: true })
            {
                Play();
            }
            else
            {
                Pause();
            }
        }

        private void Media_MediaFailed(object? sender, ExceptionRoutedEventArgs e)
        {
            _isPlaying = false;
            message.Visibility = Visibility.Visible;
        }

        private void VideoContentView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible && _resumeWhenVisible)
            {
                Play();
            }
            else if (IsVisible == false)
            {
                _resumeWhenVisible = _isPlaying;
                Pause();
            }
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isPlaying)
            {
                Pause();
            }
            else
            {
                Play();
            }
        }
    }
}
