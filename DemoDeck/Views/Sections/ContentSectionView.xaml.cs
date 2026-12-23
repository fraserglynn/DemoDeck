using DemoDeck.ViewModels.Sections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DemoDeck.Views.Sections
{
    public partial class ContentSectionView : UserControl
    {
        public ContentSectionView()
        {
            InitializeComponent();
            DataContextChanged += ContentSectionView_DataContextChanged;
            border.MouseLeftButtonDown += Border_MouseLeftButtonDown;
        }

        private void ContentSectionView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            bool isEditing = DataContext is ContentSectionViewModel { IsEditing: true };
            Focusable = isEditing;
            tile.IsHitTestVisible = isEditing == false;
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ContentSectionViewModel { IsEditing: true } section)
            {
                // Taking focus first saves whatever was being typed about the previous section.
                Focus();
                section.Select.Execute(null);
            }
        }
    }
}
