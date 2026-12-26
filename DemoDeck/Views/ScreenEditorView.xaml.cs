using DemoDeck.ViewModels.Sections;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace DemoDeck.Views
{
    public partial class ScreenEditorView : UserControl
    {
        public ScreenEditorView()
        {
            InitializeComponent();
        }

        private void WebAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox textBox)
            {
                BindingOperations.GetBindingExpression(textBox, TextBox.TextProperty)?.UpdateSource();
            }
        }

        private async void Device_DropDownOpened(object sender, EventArgs e)
        {
            if (sender is ComboBox { DataContext: CaptureDeviceViewModel device })
            {
                await device.LoadDevicesAsync();
            }
        }
    }
}
