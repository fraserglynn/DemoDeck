---
sidebar_position: 4
title: Linking screens
---

# Linking screens

Any section except a web page can open another screen when it's tapped.

![The edit screen with a tile selected, set to go to the Getting started screen when tapped](/screenshots/linking.png)

1. Press **Ctrl+Shift+E** and tap the section.
2. Under **When tapped**, choose **Go to screen**.
3. Choose the screen to open.
4. Press **Save**.

Every screen except the home screen has a **Home** button, so visitors can always get back. You can choose which corner it's in from [Settings](settings.md#appearance).

## Labels and colours

<img src="/guide/section-label.png" alt="The options for a section with a label, including where it goes when tapped and its colour" width="380" />

Give the section a **Label** so that people know what it opens. On its own, a label fills the section like a button. With text, a picture or a video, it goes underneath.

**Colour** makes a section stand out. Type a hex value such as `#0F766E`, or leave it empty to use:

- the **Accent** colour, if the section opens another screen
- the **Section background** colour, if it doesn't

Markdown sections always use the section background, so they don't have a colour option.

:::note

If you delete a screen, sections that open it stay where they are but do nothing when tapped.

:::
