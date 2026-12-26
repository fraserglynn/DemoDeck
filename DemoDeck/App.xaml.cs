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

namespace DemoDeck
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _exePath = Environment.ProcessPath ?? string.Empty;

        public App()
        {
            IServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            string deckFolder = Path.Combine(AppContext.BaseDirectory, "deck");

            services.AddSingleton<IDeckFileService>(new DeckFileService(deckFolder));
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IKioskService, KioskService>();
            services.AddSingleton<IMarkdownRenderer, MarkdownRenderer>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ISectionViewModelFactory, SectionViewModelFactory>();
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

            if (UpdateInstallHelper.IsInstall(e.Args))
            {
                InstallUpdate(e.Args);
                Shutdown();
                return;
            }

            if (LoadDeck() == false)
            {
                Shutdown();
                return;
            }

            MainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
            _serviceProvider.GetRequiredService<HomeButton>().Attach(MainWindow);
            Task.Run(() => UpdateInstallHelper.CleanUp(_exePath));
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
            base.OnExit(e);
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
