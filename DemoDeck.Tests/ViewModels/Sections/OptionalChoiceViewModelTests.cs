using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels.Sections;
using System.Windows.Controls;

namespace DemoDeck.Tests.ViewModels.Sections
{
    public class OptionalChoiceViewModelTests
    {
        [Fact]
        public void Choosing_TurnsItOnAndTurningItOffClearsIt()
        {
            OptionalChoiceViewModel choice = new OptionalChoiceViewModel(string.Empty);
            Assert.True(choice.IsOff);

            choice.Value = "a";
            Assert.True(choice.IsOn);

            choice.IsOff = true;
            Assert.False(choice.IsOn);
            Assert.Equal("", choice.Value);
        }

        [Fact]
        public void ClearingARadioButton_ChangesNothing()
        {
            OptionalChoiceViewModel choice = new OptionalChoiceViewModel("a");

            choice.IsOn = false;
            choice.IsOff = false;

            Assert.True(choice.IsOn);
            Assert.Equal("a", choice.Value);
        }

        [Fact]
        public void ReplacingTheList_KeepsTheChoice()
        {
            StaHelper.Run(() =>
            {
                OptionalChoiceViewModel choice = new OptionalChoiceViewModel("a");
                ComboBox list = new ComboBox { ItemsSource = new[] { "a", "b" }, DataContext = choice };
                list.SetBinding(ComboBox.SelectedValueProperty, nameof(OptionalChoiceViewModel.Value));
                Assert.Equal("a", list.SelectedItem);

                list.ItemsSource = new[] { "c" };

                Assert.Null(list.SelectedItem);
                Assert.Equal("a", choice.Value);
            });
        }
    }
}
