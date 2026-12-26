using DemoDeck.Helpers;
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
            else if (e.PropertyName is nameof(WebContentViewModel.Camera) or nameof(WebContentViewModel.Microphone) or nameof(WebContentViewModel.ShareSiteData))
            {
                CloseBrowser();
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
            string? profileName = _viewModel.ProfileName;
            _browser = browser;
            ShowMessage(string.Empty);
            host.Children.Add(browser);

            try
            {
                CoreWebView2Environment environment = await _viewModel.GetEnvironment();
                CoreWebView2ControllerOptions options = environment.CreateCoreWebView2ControllerOptions();
                if (profileName != null)
                {
                    options.ProfileName = profileName;
                }
                await browser.EnsureCoreWebView2Async(environment, options);

                // The section may have been closed while the browser was starting.
                if (_browser == browser && _viewModel != null)
                {
                    await ConfigureAsync(browser.CoreWebView2, _viewModel);
                }
                if (_browser == browser && _viewModel?.Address != null)
                {
                    browser.Source = _viewModel.Address;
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

        private async Task ConfigureAsync(CoreWebView2 browser, WebContentViewModel viewModel)
        {
            browser.NavigationStarting += Browser_NavigationStarting;
            browser.NewWindowRequested += Browser_NewWindowRequested;
            browser.PermissionRequested += Browser_PermissionRequested;
            browser.ProcessFailed += Browser_ProcessFailed;
            await WebLockdownHelper.ApplyAsync(browser);
            await browser.AddScriptToExecuteOnDocumentCreatedAsync(WebDeviceHelper.CreateScript(viewModel.Camera.Value, viewModel.Microphone.Value));
        }

        private void Browser_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            e.Cancel = _viewModel == null || _viewModel.IsAllowed(e.Uri) == false;
        }

        private void Browser_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;

            // Some pages open a blank window first, which would replace this one with an empty page.
            bool isWebAddress = WebAddressHelper.Parse(e.Uri) != null;
            if (_browser != null && _viewModel != null && isWebAddress && _viewModel.IsAllowed(e.Uri))
            {
                _browser.CoreWebView2.Navigate(e.Uri);
            }
        }

        private void Browser_PermissionRequested(object? sender, CoreWebView2PermissionRequestedEventArgs e)
        {
            bool canUse = _viewModel != null && _viewModel.CanUse(e.PermissionKind, e.Uri);
            e.State = canUse ? CoreWebView2PermissionState.Allow : CoreWebView2PermissionState.Deny;

            // A remembered answer would outlast a change to this section's choice, and apply to others that share its site data.
            e.SavesInProfile = false;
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
