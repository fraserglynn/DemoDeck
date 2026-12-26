using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;
using Microsoft.Web.WebView2.Core;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace DemoDeck.Tests.ViewModels.Sections
{
    public class WebContentViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Devices_AreOffByDefault()
        {
            WebContentViewModel web = Create(new WebSection { Url = "example.com" });

            Assert.True(web.Camera.IsOff);
            Assert.True(web.Microphone.IsOff);
            foreach (CoreWebView2PermissionKind kind in Enum.GetValues<CoreWebView2PermissionKind>())
            {
                Assert.False(web.CanUse(kind, "https://example.com/"));
            }
        }

        [Fact]
        public void CanUse_AllowsOnlyWhatWasChosen()
        {
            WebContentViewModel web = Create(new WebSection { Url = "example.com", Camera = "Webcam" });

            foreach (CoreWebView2PermissionKind kind in Enum.GetValues<CoreWebView2PermissionKind>())
            {
                Assert.Equal(kind == CoreWebView2PermissionKind.Camera, web.CanUse(kind, "https://example.com/"));
            }

            web.Camera.IsOff = true;
            web.Microphone.IsOn = true;
            Assert.False(web.CanUse(CoreWebView2PermissionKind.Camera, "https://example.com/"));
            Assert.False(web.CanUse(CoreWebView2PermissionKind.Microphone, "https://example.com/"));
        }

        [Fact]
        public void CanUse_KeepsToTheAllowedSites()
        {
            WebContentViewModel web = Create(new WebSection { Url = "example.com", Camera = "Webcam", AllowedSites = { "partner.com" } });

            Assert.True(web.CanUse(CoreWebView2PermissionKind.Camera, "https://example.com/"));
            Assert.True(web.CanUse(CoreWebView2PermissionKind.Camera, "https://partner.com/"));
            Assert.False(web.CanUse(CoreWebView2PermissionKind.Camera, "https://elsewhere.com/"));
        }

        [Fact]
        public void ChoosingADevice_CanBeUndoneAndSaved()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");
            GetWeb(editor).Camera.Value = "Webcam";
            GetWeb(editor).Microphone.Value = "Headset";

            editor.Undo.Execute(null);
            Assert.Equal("Webcam", GetWeb(editor).Camera.Value);
            Assert.True(GetWeb(editor).Microphone.IsOff);

            editor.Save.Execute(null);
            WebSection saved = Assert.IsType<WebSection>(_deck.Files.Load().Screens[1].Root);
            Assert.Equal("Webcam", saved.Camera);
            Assert.Equal("", saved.Microphone);
        }

        [Fact]
        public void NewSections_EachGetTheirOwnProfile()
        {
            Assert.NotEqual(Create(new WebSection()).ProfileName, Create(new WebSection()).ProfileName);
        }

        [Fact]
        public void ShareSiteData_UsesTheMainProfileUntilItIsTurnedOff()
        {
            Guid profile = Guid.NewGuid();
            WebContentViewModel web = Create(new WebSection { ProfileId = profile, ShareSiteData = true });
            Assert.Null(web.ProfileName);

            web.ShareSiteData = false;
            Assert.Equal(profile.ToString(), web.ProfileName);
        }

        [Fact]
        public void Profile_StaysTheSameWhenTheSectionIsEdited()
        {
            Guid profile = Guid.NewGuid();
            _deck.Store.Deck.Screens[1].Root = new WebSection { Url = "example.com", ProfileId = profile };
            ScreenEditorViewModel editor = _deck.CreateEditor("product");

            GetWeb(editor).Url = "example.org";
            GetWeb(editor).ShareSiteData = true;
            editor.Layout.SelectedType = SectionType.Image;
            editor.Undo.Execute(null);
            Assert.True(GetWeb(editor).ShareSiteData);

            editor.Undo.Execute(null);
            Assert.Equal(profile.ToString(), GetWeb(editor).ProfileName);

            editor.Save.Execute(null);
            WebSection saved = Assert.IsType<WebSection>(_deck.Files.Load().Screens[1].Root);
            Assert.Equal("example.org", saved.Url);
            Assert.False(saved.ShareSiteData);
            Assert.Equal(profile, saved.ProfileId);
        }

        [Fact]
        public async Task LoadingDevices_KeepsTheChoice()
        {
            _deck.Devices.Cameras.AddRange(new[] { "First", "Second" });
            CaptureDeviceViewModel camera = Create(new WebSection { Camera = "Second" }).Camera;

            await camera.LoadDevicesAsync();

            Assert.Equal(new[] { "First", "Second" }, camera.Devices);
            Assert.Equal("Second", camera.Value);
            Assert.Empty(camera.Hint);
        }

        [Fact]
        public async Task LoadingDevices_ShowsWhenTheChosenOneIsMissing()
        {
            _deck.Devices.Cameras.Add("First");
            CaptureDeviceViewModel camera = Create(new WebSection { Camera = "Unplugged" }).Camera;
            Assert.Equal("Unplugged", Assert.Single(camera.Devices));

            await camera.LoadDevicesAsync();

            Assert.Equal(new[] { "Unplugged", "First" }, camera.Devices);
            Assert.Equal(Strings.DeviceNotConnected, camera.Hint);

            camera.Value = "First";
            Assert.Empty(camera.Hint);
        }

        [Theory]
        [InlineData("First")]
        [InlineData("Unplugged")]
        public void LoadingDevices_KeepsShowingTheChoice(string device)
        {
            _deck.Devices.Cameras.AddRange(new[] { "Another", "First" });
            StaHelper.Run(() =>
            {
                CaptureDeviceViewModel camera = Create(new WebSection { Camera = device }).Camera;
                ComboBox list = new ComboBox { DataContext = camera };
                list.SetBinding(ItemsControl.ItemsSourceProperty, nameof(CaptureDeviceViewModel.Devices));
                list.SetBinding(Selector.SelectedItemProperty, nameof(CaptureDeviceViewModel.Value));

                camera.LoadDevicesAsync().GetAwaiter().GetResult();

                Assert.True(list.Items.Count > 1);
                Assert.Equal(device, list.SelectedItem);
                Assert.Equal(device, camera.Value);
            });
        }

        [Fact]
        public async Task LoadingDevices_SaysWhenThereAreNone()
        {
            CaptureDeviceViewModel microphone = Create(new WebSection()).Microphone;
            Assert.Empty(microphone.Hint);

            await microphone.LoadDevicesAsync();

            Assert.Equal(Strings.DeviceNoneFound, microphone.Hint);
        }

        private WebContentViewModel Create(WebSection section)
        {
            ContentSectionViewModel content = Assert.IsType<ContentSectionViewModel>(_deck.SectionFactory.Create(section, null));
            return Assert.IsType<WebContentViewModel>(content.Content);
        }

        private static WebContentViewModel GetWeb(ScreenEditorViewModel editor)
        {
            return Assert.IsType<WebContentViewModel>(editor.Layout.SelectedSection?.Content);
        }
    }
}
