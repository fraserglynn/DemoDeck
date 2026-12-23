using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Services;
using Microsoft.Web.WebView2.Core;

namespace DemoDeck.ViewModels.Sections
{
    public class WebContentViewModel : SectionContentViewModel
    {
        private readonly IWebEnvironmentService _webEnvironmentService;

        public override SectionType Type => SectionType.Web;

        public string Url
        {
            get => Get(string.Empty);
            set => Set(value);
        }

        public string AllowedSites
        {
            get => Get(string.Empty);
            set => Set(value);
        }

        public Uri? Address => WebAddressHelper.Parse(Url);

        public WebContentViewModel(WebSection section, IWebEnvironmentService webEnvironmentService)
        {
            _webEnvironmentService = webEnvironmentService;
            Url = section.Url;
            AllowedSites = string.Join(Environment.NewLine, section.AllowedSites);
        }

        public Task<CoreWebView2Environment> GetEnvironment()
        {
            return _webEnvironmentService.GetEnvironment();
        }

        public bool IsAllowed(string address)
        {
            return WebAddressHelper.IsAllowed(address, Url, GetAllowedSites());
        }

        public override Section ToModel()
        {
            return new WebSection { Url = Url.Trim(), AllowedSites = GetAllowedSites() };
        }

        private List<string> GetAllowedSites()
        {
            return AllowedSites.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}
