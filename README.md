# HS2 FSR

A BepInEx 5 (Mono) plugin for Honey Select 2 Libido DX that renders 3D graphics at a lower resolution and then upscales them using AMD FSR 1.0.

> **Status: Alpha, not yet tested in-game.**

Modes: Off, UltraQuality, Quality, Balanced, and Performance, with an additional Sharpness slider (F1).

If `fsr1.unity3d` is missing, the plugin falls back to standard bilinear upscaling (**not FSR**).

## Building

1. **Shader:** Open Unity using the same version as the game. Copy the contents of `UnityBundle/Assets` into `Assets`, then select **Tools > Build FSR Bundle**.
2. **Plugin:** Run the following commands:

   `cd Plugin`

   `dotnet build -c Release -p:GamePath="D:\...\HoneySelect2"`

## Installation

Copy `HS2FSR.dll` and `fsr1.unity3d` into `BepInEx/plugins/HS2FSR/`.

Do not install this alongside the XeSS plugin.

## Credits

FSR 1.0 by AMD, licensed under the MIT License (`UnityBundle/Assets/FSR-license.txt`).
