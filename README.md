# HS2 FSR

Plugin BepInEx 5 (Mono) untuk Honey Select 2 Libido DX: render 3D di resolusi lebih rendah, lalu di-upscale dengan AMD FSR 1.0.

> **Status: alpha, belum dites di game.**

Mode: Off, UltraQuality, Quality, Balanced, Performance, plus slider Sharpness (F1).
Tanpa `fsr1.unity3d`, plugin memakai upscale bilinear biasa (**bukan FSR**).

## Build
1. Shader: di Unity dengan versi yang sama seperti game, salin isi `UnityBundle/Assets` ke `Assets`, lalu **Tools > Build FSR Bundle**.
2. Plugin: `cd Plugin` lalu `dotnet build -c Release -p:GamePath="D:\...\HoneySelect2"`.

## Pasang
Salin `HS2FSR.dll` dan `fsr1.unity3d` ke `BepInEx/plugins/HS2FSR/`. Jangan pasang bersamaan dengan plugin XeSS.

## Kredit
FSR 1.0 oleh AMD, lisensi MIT (`UnityBundle/Assets/FSR-license.txt`).
