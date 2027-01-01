# HMDDimmer

A Beat Saber PC mod that darkens the headset view, for when your HMD is still too bright at its lowest brightness setting.

> **Status:** experimental (0.1.1).

## Features

- Adjust brightness from 10% to 100% in game
- Toggle on/off without restarting
- Applies to the headset's main camera, in menus and during gameplay
- Settings are saved between sessions

## Requirements

- Beat Saber 1.40.8 (PC)
- BSIPA 4.3.0 or later
- BeatSaberMarkupLanguage (BSML) 1.12.0 or later

## Build and install

You need the [.NET SDK](https://dotnet.microsoft.com/download) and a Beat Saber install with the mods above.

1. Close Beat Saber.
2. Run this in the project folder, using your own game path:

```
dotnet build -c Release -p:BeatSaberDir="C:\Program Files (x86)\Steam\steamapps\common\Beat Saber"
```

The build copies `HMDDimmer.dll` into the game's `Plugins` folder.

## Usage

On the solo song selection screen, open the **MODS** tab on the left panel and choose **HMD Brightness**.

## How it works

A `CommandBuffer` on the main camera draws a cube around your head after rendering, multiplying the image by the brightness value.

## Notes

- The game's default desktop mirror copies the headset image, so it gets darker too.
- Separate cameras such as Camera2 should not be affected.
