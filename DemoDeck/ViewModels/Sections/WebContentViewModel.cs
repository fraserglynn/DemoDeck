using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using Microsoft.Web.WebView2.Core;

namespace DemoDeck.ViewModels.Sections
{
    public class WebContentViewModel : SectionContentViewModel
    {
        private readonly IWebEnvironmentService _webEnvironmentService;
        private readonly Guid _profileId;

        public override SectionType Type => SectionType.Web;

        // Web pages handle their own taps.
        public override bool CanBeTile => false;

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

        public bool ShareSiteData
        {
            get => Get(false);
            set => Set(value);
        }

        // Cookies and site data belong to a browser profile. Sections that share them use the browser's main one, which has no name.
        public string? ProfileName => ShareSiteData ? null : _profileId.ToString();

        public CaptureDeviceViewModel Camera { get; }
        public CaptureDeviceViewModel Microphone { get; }

        public Uri? Address => WebAddressHelper.Parse(Url);

        public WebContentViewModel(WebSection section, IWebEnvironmentService webEnvironmentService, ICaptureDeviceService captureDeviceService)
        {
            _webEnvironmentService = webEnvironmentService;
            _profileId = section.ProfileId == Guid.Empty ? Guid.NewGuid() : section.ProfileId;
            Url = section.Url;
            AllowedSites = string.Join(Environment.NewLine, section.AllowedSites);
            ShareSiteData = section.ShareSiteData;
            Camera = new CaptureDeviceViewModel(Strings.Camera, Strings.CameraAllow, section.Camera, captureDeviceService.GetCamerasAsync);
            Camera.PropertyChanged += (_, e) => NotifyDeviceChanged(nameof(Camera), e.PropertyName);
            Microphone = new CaptureDeviceViewModel(Strings.Microphone, Strings.MicrophoneAllow, section.Microphone, captureDeviceService.GetMicrophonesAsync);
            Microphone.PropertyChanged += (_, e) => NotifyDeviceChanged(nameof(Microphone), e.PropertyName);
        }

        public Task<CoreWebView2Environment> GetEnvironment()
        {
            return _webEnvironmentService.GetEnvironment();
        }

        public bool IsAllowed(string address)
        {
            return WebAddressHelper.IsAllowed(address, Url, GetAllowedSites());
        }

        public bool CanUse(CoreWebView2PermissionKind kind, string address)
        {
            switch (kind)
            {
                case CoreWebView2PermissionKind.Camera:
                    return Camera.Value.Length > 0 && IsAllowed(address);
                case CoreWebView2PermissionKind.Microphone:
                    return Microphone.Value.Length > 0 && IsAllowed(address);
                default:
                    return false;
            }
        }

        public override Section ToModel()
        {
            return new WebSection
            {
                Url = Url.Trim(),
                AllowedSites = GetAllowedSites(),
                Camera = Camera.Value,
                Microphone = Microphone.Value,
                ShareSiteData = ShareSiteData,
                ProfileId = _profileId
            };
        }

        private void NotifyDeviceChanged(string device, string? change)
        {
            if (change == nameof(CaptureDeviceViewModel.Value))
            {
                OnPropertyChanged(device);
            }
        }

        private List<string> GetAllowedSites()
        {
            return AllowedSites.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}
