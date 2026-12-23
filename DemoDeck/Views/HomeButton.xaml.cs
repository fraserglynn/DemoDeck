using DemoDeck.Models;
using DemoDeck.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace DemoDeck.Views
{
    public partial class HomeButton : Window
    {
        private const double EdgeMargin = 24;

        private readonly MainViewModel _viewModel;

        public HomeButton(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        public void Attach(Window owner)
        {
            Owner = owner;
            owner.SizeChanged += (_, _) => Reposition();
            Update();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.IsHomeButtonVisible) || e.PropertyName == nameof(MainViewModel.HomeButtonPosition))
            {
                Update();
            }
        }

        private void Update()
        {
            if (_viewModel.IsHomeButtonVisible)
            {
                Reposition();
                Show();
            }
            else
            {
                Hide();
            }
        }

        private void Reposition()
        {
            PresentationSource? source = PresentationSource.FromVisual(Owner);
            if (source?.CompositionTarget == null)
            {
                return;
            }

            Matrix fromDevice = source.CompositionTarget.TransformFromDevice;
            Point topLeft = fromDevice.Transform(Owner.PointToScreen(new Point(0, 0)));
            HomeButtonPosition position = _viewModel.HomeButtonPosition;
            bool isLeft = position == HomeButtonPosition.TopLeft || position == HomeButtonPosition.BottomLeft;
            bool isTop = position == HomeButtonPosition.TopLeft || position == HomeButtonPosition.TopRight;

            Left = topLeft.X + (isLeft ? EdgeMargin : Owner.ActualWidth - Width - EdgeMargin);
            Top = topLeft.Y + (isTop ? EdgeMargin : Owner.ActualHeight - Height - EdgeMargin);
        }
    }
}
