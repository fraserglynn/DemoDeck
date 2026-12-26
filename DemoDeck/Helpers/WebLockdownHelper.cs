using Microsoft.Web.WebView2.Core;

namespace DemoDeck.Helpers
{
    // Closes off the parts of the browser that visitors could use to leave DemoDeck or see what others have typed.
    public static class WebLockdownHelper
    {
        // The browser's own file picker setting misses frames from other sites, so this covers those. It also turns off printing.
        private const string Script = """
            (() => {
                const isFilePicker = target => target instanceof HTMLInputElement && target.type === 'file';

                window.addEventListener('click', e => {
                    if (isFilePicker(e.composedPath()[0])) {
                        e.preventDefault();
                    }
                }, true);

                for (const name of ['click', 'showPicker']) {
                    const original = HTMLInputElement.prototype[name];
                    HTMLInputElement.prototype[name] = function () {
                        if (!isFilePicker(this)) {
                            original.call(this);
                        }
                    };
                }

                window.print = () => { };
            })();
            """;

        public static async Task ApplyAsync(CoreWebView2 browser)
        {
            browser.Settings.AreDefaultContextMenusEnabled = false;
            browser.Settings.AreDevToolsEnabled = false;
            browser.Settings.AreBrowserAcceleratorKeysEnabled = false;
            browser.Settings.IsStatusBarEnabled = false;
            browser.Settings.IsGeneralAutofillEnabled = false;
            browser.Settings.IsPasswordAutosaveEnabled = false;
            browser.Settings.HiddenPdfToolbarItems = CoreWebView2PdfToolbarItems.Save | CoreWebView2PdfToolbarItems.SaveAs | CoreWebView2PdfToolbarItems.Print;

            browser.LaunchingExternalUriScheme += (_, e) => e.Cancel = true;
            browser.DownloadStarting += (_, e) => e.Cancel = true;
            browser.ScreenCaptureStarting += (_, e) => e.Cancel = true;

            // The file picker setting only works once page events are turned on.
            await browser.CallDevToolsProtocolMethodAsync("Page.enable", "{}");
            await browser.CallDevToolsProtocolMethodAsync("Page.setInterceptFileChooserDialog", """{"enabled":true}""");
            await browser.AddScriptToExecuteOnDocumentCreatedAsync(Script);
            await ForgetPermissionsAsync(browser.Profile);
        }

        // The browser doesn't ask again about anything it was once told to remember, which earlier versions let it do.
        private static async Task ForgetPermissionsAsync(CoreWebView2Profile profile)
        {
            foreach (CoreWebView2PermissionSetting setting in await profile.GetNonDefaultPermissionSettingsAsync())
            {
                await profile.SetPermissionStateAsync(setting.PermissionKind, setting.PermissionOrigin, CoreWebView2PermissionState.Default);
            }
        }
    }
}
