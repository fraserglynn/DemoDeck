using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DemoDeck.Views.Sections
{
    // Leaves input alone unless it can be tapped, so that scrolling and playing videos still work inside it.
    public class TileButton : Button
    {
        public static readonly DependencyProperty IsTileProperty = DependencyProperty.Register(nameof(IsTile), typeof(bool), typeof(TileButton), new PropertyMetadata(false));
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(nameof(CornerRadius), typeof(double), typeof(TileButton), new PropertyMetadata(0.0, OnCornerRadiusChanged));

        public bool IsTile
        {
            get => (bool)GetValue(IsTileProperty);
            set => SetValue(IsTileProperty, value);
        }

        public double CornerRadius
        {
            get => (double)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (IsTile)
            {
                base.OnMouseLeftButtonDown(e);
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (IsTile)
            {
                base.OnMouseLeftButtonUp(e);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (IsTile)
            {
                base.OnKeyDown(e);
            }
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateClip();
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return IsTile ? base.OnCreateAutomationPeer() : new FrameworkElementAutomationPeer(this);
        }

        private static void OnCornerRadiusChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            ((TileButton)sender).UpdateClip();
        }

        private void UpdateClip()
        {
            Clip = new RectangleGeometry(new Rect(RenderSize), CornerRadius, CornerRadius);
        }
    }
}
