using DemoDeck.Models;
using DemoDeck.ViewModels.Sections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;

namespace DemoDeck.Views.Sections
{
    public partial class SplitSectionView : UserControl
    {
        private const double SplitterSize = 12;

        public SplitSectionView()
        {
            InitializeComponent();
            DataContextChanged += SplitSectionView_DataContextChanged;
        }

        private void SplitSectionView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is SplitSectionViewModel oldSplit)
            {
                oldSplit.PropertyChanged -= Split_PropertyChanged;
            }
            if (e.NewValue is SplitSectionViewModel newSplit)
            {
                newSplit.PropertyChanged += Split_PropertyChanged;
            }
            Build();
        }

        private void Split_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SplitSectionViewModel.Ratio) && sender is SplitSectionViewModel split)
            {
                SetTrackSize(split, 0, split.Ratio);
                SetTrackSize(split, 2, 1 - split.Ratio);
            }
        }

        private void SetTrackSize(SplitSectionViewModel split, int track, double share)
        {
            GridLength length = new GridLength(share, GridUnitType.Star);
            if (split.Direction == SplitDirection.LeftRight)
            {
                grid.ColumnDefinitions[track].Width = length;
            }
            else
            {
                grid.RowDefinitions[track].Height = length;
            }
        }

        private void Build()
        {
            grid.Children.Clear();
            grid.ColumnDefinitions.Clear();
            grid.RowDefinitions.Clear();

            if (DataContext is SplitSectionViewModel split)
            {
                AddTracks(split);
                AddSection(nameof(SplitSectionViewModel.First), 0);
                AddSection(nameof(SplitSectionViewModel.Second), 2);
                if (split.IsEditing)
                {
                    AddSplitter(split);
                }
            }
        }

        private void AddTracks(SplitSectionViewModel split)
        {
            GridLength first = new GridLength(split.Ratio, GridUnitType.Star);
            GridLength middle = new GridLength(split.IsEditing ? SplitterSize : 0);
            GridLength second = new GridLength(1 - split.Ratio, GridUnitType.Star);

            foreach (GridLength length in new[] { first, middle, second })
            {
                if (split.Direction == SplitDirection.LeftRight)
                {
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = length });
                }
                else
                {
                    grid.RowDefinitions.Add(new RowDefinition { Height = length });
                }
            }
        }

        private void AddSection(string propertyName, int track)
        {
            ContentControl section = new ContentControl { Focusable = false };
            section.SetBinding(ContentControl.ContentProperty, new Binding(propertyName));
            AddToTrack(section, track);
        }

        private void AddSplitter(SplitSectionViewModel split)
        {
            bool isLeftRight = split.Direction == SplitDirection.LeftRight;
            GridSplitter splitter = new GridSplitter
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                ResizeDirection = isLeftRight ? GridResizeDirection.Columns : GridResizeDirection.Rows,
                ResizeBehavior = GridResizeBehavior.PreviousAndNext,
                Background = (Brush)FindResource("EditorBorder")
            };
            splitter.DragCompleted += Splitter_DragCompleted;
            AddToTrack(splitter, 1);
        }

        private void Splitter_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            if (DataContext is SplitSectionViewModel split)
            {
                bool isLeftRight = split.Direction == SplitDirection.LeftRight;
                double first = isLeftRight ? grid.ColumnDefinitions[0].ActualWidth : grid.RowDefinitions[0].ActualHeight;
                double second = isLeftRight ? grid.ColumnDefinitions[2].ActualWidth : grid.RowDefinitions[2].ActualHeight;
                split.Resize(Math.Round(first / (first + second), 4));
            }
        }

        private void AddToTrack(UIElement element, int track)
        {
            Grid.SetColumn(element, grid.ColumnDefinitions.Count > 0 ? track : 0);
            Grid.SetRow(element, grid.RowDefinitions.Count > 0 ? track : 0);
            grid.Children.Add(element);
        }
    }
}
