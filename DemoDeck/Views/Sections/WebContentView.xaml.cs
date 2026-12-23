using DemoDeck.Resources;
using DemoDeck.ViewModels.Sections;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;

namespace DemoDeck.Views.Sections
{
    public partial class WebContentView : UserControl
    {
        private WebContentViewModel? _viewModel;
        private WebView2CompositionControl? _browser;

        public WebContentView()
        {
            InitializeComponent();
            Loaded += WebContentView_Loaded;
            Unloaded += WebContentView_Unloaded;
        }

        private void WebContentView_Loaded(object sender, RoutedEventArgs e)
        {
            if (_viewModel == null && DataContext is WebContentViewModel viewModel)
            {
                _viewModel = viewModel;
                _viewModel.PropertyChanged += ViewModel_PropertyChanged;
                ShowAddress();
            }
        }

        private void WebContentView_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
                _viewModel = null;
            }
            CloseBrowser();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WebContentViewModel.Url))
            {
                ShowAddress();
            }
        }

        private async void ShowAddress()
        {
            if (_viewModel?.Address == null)
            {
                CloseBrowser();
                ShowMessage(Strings.WebMissingAddress);
                return;
            }

            if (_browser != null)
            {
                _browser.Source = _viewModel.Address;
                return;
            }

            // Unlike WebView2, this draws as part of the app, so the section's rounded corners apply to it.
            WebView2CompositionControl browser = new WebView2CompositionControl();
            _browser = browser;
            ShowMessage(string.Empty);
            host.Children.Add(browser);

            try
            {
                await browser.EnsureCoreWebView2Async(await _viewModel.GetEnvironment());

                // The section may have been closed while the browser was starting.
                if (_browser == browser && _viewModel?.Address != null)
                {
                    Configure(browser.CoreWebView2);
                    browser.Source = _viewModel.Address;
                    await browser.CoreWebView2.CallDevToolsProtocolMethodAsync("Emulation.setScrollbarsHidden", "{\"hidden\":true}");
                }
            }
            catch (WebView2RuntimeNotFoundException)
            {
                ShowFailure(browser, Strings.WebRuntimeMissing);
            }
            catch (Exception exception) when (exception is COMException or InvalidOperationException or UnauthorizedAccessException)
            {
                ShowFailure(browser, string.Format(Strings.WebFailed, exception.Message));
            }
        }

        private void Configure(CoreWebView2 browser)
        {
            browser.Settings.AreDefaultContextMenusEnabled = false;
            browser.Settings.AreDevToolsEnabled = false;
            browser.Settings.AreBrowserAcceleratorKeysEnabled = false;
            browser.Settings.IsStatusBarEnabled = false;
            browser.NavigationStarting += Browser_NavigationStarting;
            browser.NewWindowRequested += Browser_NewWindowRequested;
            browser.LaunchingExternalUriScheme += (_, e) => e.Cancel = true;
            browser.ProcessFailed += Browser_ProcessFailed;
        }

        private void Browser_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            e.Cancel = _viewModel == null || _viewModel.IsAllowed(e.Uri) == false;
        }

        private void Browser_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            if (_browser != null && _viewModel != null && _viewModel.IsAllowed(e.Uri))
            {
                _browser.CoreWebView2.Navigate(e.Uri);
            }
        }

        private void Browser_ProcessFailed(object? sender, CoreWebView2ProcessFailedEventArgs e)
        {
            if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited)
            {
                _browser?.Reload();
            }
            else if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.BrowserProcessExited)
            {
                Dispatcher.BeginInvoke(() =>
                {
                    CloseBrowser();
                    ShowAddress();
                });
            }
        }

        private void ShowFailure(WebView2CompositionControl browser, string text)
        {
            if (_browser == browser)
            {
                CloseBrowser();
                ShowMessage(text);
            }
        }

        private void ShowMessage(string text)
        {
            message.Text = text;
        }

        private void CloseBrowser()
        {
            if (_browser != null)
            {
                host.Children.Remove(_browser);
                _browser.Dispose();
                _browser = null;
            }
        }
    }
}
