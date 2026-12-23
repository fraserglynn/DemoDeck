using Microsoft.Web.WebView2.Core;

namespace DemoDeck.Services
{
    /// <summary>
    /// Provides the browser environment shared by all web sections.
    /// </summary>
    public interface IWebEnvironmentService
    {
        /// <summary>
        /// Gets the shared browser environment.
        /// </summary>
        Task<CoreWebView2Environment> GetEnvironment();
    }
}
