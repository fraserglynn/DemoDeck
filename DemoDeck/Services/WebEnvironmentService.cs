using Microsoft.Web.WebView2.Core;
using System.IO;

namespace DemoDeck.Services
{
    public class WebEnvironmentService : IWebEnvironmentService
    {
        private Task<CoreWebView2Environment>? _environment;

        public Task<CoreWebView2Environment> GetEnvironment()
        {
            if (_environment == null || _environment.IsFaulted)
            {
                string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                CoreWebView2EnvironmentOptions options = new CoreWebView2EnvironmentOptions { ScrollBarStyle = CoreWebView2ScrollbarStyle.FluentOverlay };
                _environment = CoreWebView2Environment.CreateAsync(null, Path.Combine(localData, "DemoDeck", "WebView2"), options);
            }
            return _environment;
        }
    }
}
