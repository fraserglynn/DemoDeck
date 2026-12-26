<div align="center">
  <!-- The logo is inside the heading so there's less of a gap between them -->
  <h1><img src="docs/images/demodeck.png" alt="" width="128"><br>DemoDeck</h1>
  <p>A full screen app for demo touchscreens at trade shows. Build your own screens from text, pictures, videos and web pages, then let visitors tap their way around.</p>
  <p><a href="https://github.com/FraserGlynn/DemoDeck/actions/workflows/build-and-test.yml"><img src="https://github.com/FraserGlynn/DemoDeck/actions/workflows/build-and-test.yml/badge.svg?branch=main" alt="Build and Test"></a></p>
  <img src="docs/images/screenshots/home.png" alt="The home screen of DemoDeck's built-in guide" width="800">
</div>

## Installing

Download the zip from the [latest release](https://github.com/FraserGlynn/DemoDeck/releases/latest), extract `DemoDeck.exe` into a folder of its own and run it. The first time you run it, a built-in guide shows you how to build your own screens.

DemoDeck needs 64-bit Windows 10 (version 1809) or later. Web pages also need the [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), which is already part of Windows 11.

To update, open settings and press **Check for updates**.

## Using DemoDeck

DemoDeck fills the screen and stays on top, so visitors stay in your screens. Staff use the keyboard:

| Shortcut | What it does |
| --- | --- |
| Ctrl+Shift+E | Opens the edit screen, where you'll also find settings |
| Ctrl+Shift+Q | Exits DemoDeck |

Your screens are saved in the `deck` folder next to `DemoDeck.exe`. Copy both to another computer to use the same screens there. When you stop using a picture, video or piece of text, its file is deleted from this folder, so keep your originals somewhere else.

Web pages can't download or upload files, print, or use the camera, microphone or location.

If something goes wrong while visitors are using it, DemoDeck keeps running and saves the details in `DemoDeck.log`, next to `DemoDeck.exe`.

## License

DemoDeck is released under the [MIT License](LICENSE).
