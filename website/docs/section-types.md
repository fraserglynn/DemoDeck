---
sidebar_position: 3
title: Section types
---

# Section types

Choose what a section shows with **This section shows**, on the right of the edit screen. Every type except a web page can also have a label and [open another screen](linking-screens.md) when it's tapped.

![A screen with one of each: Markdown, a picture, a video and a web page](/screenshots/examples.png)

## Nothing, or just a label

A section with only a label makes a simple button. Leave the label empty as well for a blank space.

## Markdown

Markdown is a way of writing formatted text. You can use:

| To get | Type |
| --- | --- |
| A heading | `# Heading`, or `## Smaller heading` |
| **Bold** | `**bold**` |
| *Italic* | `*italic*` |
| ~~Strikethrough~~ | `~~strikethrough~~` |
| A bulleted list | `- Item` on each line |
| A numbered list | `1. Item` on each line |
| A quote | `> Quote` |
| `Code` | `` `code` `` |
| A line | `---` with an empty line above it |

Tables work too:

```markdown
| Model | Price |
| --- | --- |
| Small | £20 |
| Large | £35 |
```

**Insert an image** copies a picture into your deck and adds it to the end of the text. You can then move that line to wherever you want it. **Import a file** replaces the text with the contents of a Markdown or text file.

If there's more text than fits, visitors can scroll it. Links show as plain text, and HTML isn't shown.

## Image

Press **Choose an image** and pick a PNG, JPEG, BMP or GIF file. Animated GIFs show as a still picture.

The whole picture is shown unless you tick **Fill the section, cropping the edges**.

## Video

Press **Choose a video** and pick an MP4, M4V, MOV, WMV or AVI file. MP4 files with H.264 video work best.

| Option | What it does |
| --- | --- |
| **Play automatically** | Starts the video when its screen opens |
| **Repeat** | Starts again from the beginning when it finishes |
| **Mute** | Plays without sound |

All three are on to begin with. Tapping a video plays or pauses it, unless the section opens another screen. Videos pause when visitors leave the screen and carry on when they come back.

## Web page

Type the **Web address** and press Enter.

<img src="/guide/section-web.png" alt="The options for a web page: its address, allowed sites, camera, microphone and whether it shares cookies and site data" width="380" />

### Allowed sites

Visitors can follow links to any site unless you list the ones to allow, one per line. `example.com` also allows its subdomains, such as `shop.example.com`. The site in the web address is always allowed.

Links that would open a new window open in the same section instead.

### Camera and microphone

Web pages can't use a camera or microphone unless you choose which one under **Use this camera** or **Use this microphone**. If you've listed allowed sites, other sites can't use it.

### Cookies and site data

Each web page section keeps its own cookies and site data, so signing in to a website in one section doesn't sign you in to it in the others. If you want some sections to share them, tick **Share cookies and site data** on each of those sections.

### What's different from a browser

- Web pages stay as visitors left them, even when they go to another screen and back
- Downloads, printing, choosing files and the right-click menu are turned off, so [visitors stay in DemoDeck](keeping-visitors-in.md)
- Web pages handle their own taps, so a web page section can't have a label or open another screen

:::note

Websites can remember visitors between visits, as they do in a normal browser. If someone signs in to a website, the next visitor may still be signed in. To clear everything, exit DemoDeck and delete the folder `%LOCALAPPDATA%\DemoDeck\WebView2`.

:::
