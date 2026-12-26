---
sidebar_position: 8
title: Troubleshooting
---

# Troubleshooting

## The deck couldn't be opened

If the message says that access is denied, DemoDeck is in a folder that you can't save files in. See [Your changes couldn't be saved](#your-changes-couldnt-be-saved).

Otherwise, DemoDeck can't read `deck.json`, usually because it's been edited by hand or is damaged. It hasn't changed anything.

If you have a [backup](moving-and-updating.md#backing-up), exit DemoDeck and replace the `deck` folder with it. If you don't, rename the `deck` folder and run DemoDeck again to start with the built-in guide. Your text, pictures and videos are still in the folder you renamed.

## Your changes couldn't be saved

DemoDeck needs to be in a folder that you can save files in, which `Program Files` usually isn't. Exit DemoDeck, move `DemoDeck.exe` and the `deck` folder somewhere else, such as `C:\DemoDeck`, and run it from there.

## A video can't be played

Convert it to an MP4 file with H.264 video, then choose the new file. Free tools such as [HandBrake](https://handbrake.fr/) can do this.

## A web page can't be shown

If it says that the Microsoft Edge WebView2 Runtime isn't installed, [download it from Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/) and restart DemoDeck.

If the page is blank, check the internet connection and the web address.

## A link on a web page does nothing

The link probably goes to a site that isn't in the section's [allowed sites](section-types.md#allowed-sites). Links that download a file or open another app are always blocked.

## A web page can't use the camera or microphone

Edit the section and check that **Use this camera** or **Use this microphone** is chosen. If it says **The one you chose isn't connected**, plug it in or choose another one.

## Nothing happens when a section is tapped

- Check that **When tapped** is set to **Go to screen**, and that a screen is chosen. If that screen was deleted, choose another one.
- Sections don't open other screens in the edit screen. Press **Save** first, then try it.

## DemoDeck won't update

- If it says that its folder is read-only, move `DemoDeck.exe` and the `deck` folder to one that you can save files in
- If it can't check for updates or download one, you can [update without an internet connection](moving-and-updating.md#updating-without-an-internet-connection)

## Something else

DemoDeck writes errors to `DemoDeck.log`, next to `DemoDeck.exe`. If you can't work out what's wrong, [report an issue on GitHub](https://github.com/FraserGlynn/DemoDeck/issues) and include what's in the log. Issues are public, so check the log for anything private first.
