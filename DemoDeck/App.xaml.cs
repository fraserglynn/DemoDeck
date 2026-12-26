using DemoDeck.Helpers;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using DemoDeck.ViewModels;
using DemoDeck.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

namespace DemoDeck
{
    public partial class App : Application
    {
        private const int ExitCleanUpTime = 2000;
        private const int OtherCopyClosingTime = 5000;

        private readonly IServiceProvider _serviceProvider;
        private readonly string _exePath = Environment.ProcessPath ?? string.Empty;
        private bool _hasStarted;
        private bool _isShowingError;

        public App()
        {
            IServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            string deckFolder = Path.Combine(AppContext.BaseDirectory, "deck");
            string errorLogPath = Path.Combine(AppContext.BaseDirectory, "DemoDeck.log");

            services.AddSingleton<ICaptureDeviceService, CaptureDeviceService>();
            services.AddSingleton<IDeckFileService>(new DeckFileService(deckFolder));
            services.AddSingleton<IDeckSaveService, DeckSaveService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IErrorLogService>(new ErrorLogService(errorLogPath));
            services.AddSingleton<IKioskService, KioskService>();
            services.AddSingleton<IMarkdownRenderer, MarkdownRenderer>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ISectionViewModelFactory, SectionViewModelFactory>();
            services.AddSingleton<ISingleInstanceService>(_ => new SingleInstanceService("DemoDeck"));
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<IUpdateService>(new UpdateService(new HttpClient(), _exePath, VersionHelper.GetCurrent()));
            services.AddSingleton<IWebEnvironmentService, WebEnvironmentService>();

            services.AddSingleton<DeckStore>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<HomeButton>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += AppDomain_UnhandledException;

            if (UpdateInstallHelper.IsInstall(e.Args))
            {
                InstallUpdate(e.Args);
                Shutdown();
                return;
            }

            ISingleInstanceService singleInstanceService = _serviceProvider.GetRequiredService<ISingleInstanceService>();
            singleInstanceService.OpenedAgain += (_, _) => Dispatcher.BeginInvoke(ShowMainWindow);
            if (singleInstanceService.TryStart(OtherCopyClosingTime) == false || LoadDeck() == false)
            {
                Shutdown();
                return;
            }

            MainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
            _serviceProvider.GetRequiredService<HomeButton>().Attach(MainWindow);
            _hasStarted = true;
            CheckForUpdate();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_hasStarted)
            {
                _serviceProvider.GetRequiredService<IDeckSaveService>().RemoveUnusedFilesAsync().Wait(ExitCleanUpTime);
            }
            if (_serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
            base.OnExit(e);
        }

        // Cleaning up first stops it deleting an update that's being downloaded.
        private async void CheckForUpdate()
        {
            await Task.Run(() => UpdateInstallHelper.CleanUp(_exePath));
            await _serviceProvider.GetRequiredService<MainViewModel>().CheckForUpdateAsync();
        }

        // Carrying on after an error keeps visitors in DemoDeck, where closing would leave them at the desktop.
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            _serviceProvider.GetRequiredService<IErrorLogService>().Write(e.Exception);

            if (_hasStarted == false)
            {
                ShowError(Strings.StartFailed, e.Exception);
                Shutdown();
            }
            else if (_serviceProvider.GetRequiredService<MainViewModel>().IsPresenting == false)
            {
                ShowError(Strings.UnexpectedError, e.Exception);
            }
        }

        private void AppDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                _serviceProvider.GetRequiredService<IErrorLogService>().Write(exception);
            }
        }

        private void ShowMainWindow()
        {
            if (MainWindow != null)
            {
                MainWindow.WindowState = WindowState.Maximized;
                MainWindow.Activate();
            }
        }

        private void ShowError(string message, Exception exception)
        {
            // An error that keeps happening would otherwise pile up messages.
            if (_isShowingError)
            {
                return;
            }

            _isShowingError = true;
            _serviceProvider.GetRequiredService<IDialogService>().ShowError(string.Format(message, exception.Message));
            _isShowingError = false;
        }

        private void InstallUpdate(string[] args)
        {
            try
            {
                UpdateInstallHelper.Install(args, _exePath);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _serviceProvider.GetRequiredService<IDialogService>().ShowError(string.Format(Strings.UpdateInstallFailed, exception.Message));
            }
            Process.Start(args[2]).Dispose();
        }

        private bool LoadDeck()
        {
            try
            {
                IDeckFileService deckFileService = _serviceProvider.GetRequiredService<IDeckFileService>();
                _serviceProvider.GetRequiredService<DeckStore>().Deck = deckFileService.Load();
                return true;
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
            {
                _serviceProvider.GetRequiredService<IDialogService>().ShowError(string.Format(Strings.LoadFailed, exception.Message));
                return false;
            }
        }
    }
}
