using DemoDeck.Services;
using DemoDeck.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace DemoDeck.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly IKioskService _kioskService;

        public MainWindow(MainViewModel viewModel, IKioskService kioskService)
        {
            _viewModel = viewModel;
            _kioskService = kioskService;

            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseRequested += (_, _) => Close();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            _kioskService.Attach(this);
            _viewModel.Start();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            e.Cancel = _viewModel.CanClose() == false;
            base.OnClosing(e);
        }
    }
}
