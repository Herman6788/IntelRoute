# IntelRoute

[繁體中文](README.zh-Hant.md) · [简体中文](README.zh-Hans.md) · **English**

A Windows tray app for people running local AI on a laptop with Intel integrated graphics and an NVIDIA GPU. Set browsers, chat and office apps to prefer the integrated GPU so they can leave more NVIDIA memory available for inference.

[Download for Windows x64](https://github.com/Herman6788/IntelRoute/releases/latest) · [MIT license](LICENSE)

## Get started

1. Extract the ZIP into a permanent folder and open **IntelRoute.exe**. The portable build is unsigned. You can also build it locally.
2. Choose English, 繁體中文 or 简体中文 at the bottom. IntelRoute remembers your choice.
3. Select an app or choose **Add app** to pick a desktop executable. Choose **Intel power saving**, **NVIDIA high performance** or **Let Windows decide**. Restart the affected app.
4. For automatic routing, open **Settings → Automatic routing**. This is off on first run. **Start at sign-in** is optional.

The list shows saved preferences. Check actual usage in Task Manager under the GPU engine column. Some apps choose their own adapter. External monitors wired to NVIDIA still need display memory. The labels assume Windows maps power saving to Intel and high performance to NVIDIA. Check this in Windows Graphics settings first.

## What changes

- Every two minutes while enabled, IntelRoute checks known paths, running apps and selected Store packages. The allowlist is in [IntelRoute.cs](IntelRoute.cs). Unknown apps are left alone. An updated executable with a new path may need a new manual choice.
- Existing settings take priority over automatic routing. **Undo manual** restores the earlier preference for that app. If automatic routing is on, an eligible app with no original setting can immediately return to Intel.
- **Restore and pause** undoes tracked changes and stops automatic routing. Changes made elsewhere are preserved when they differ from the last value written. Exiting alone leaves preferences in place.
- To remove the tool, restore and pause, disable start at sign-in, exit from the tray and delete the extracted folder.

## Privacy and compatibility

Windows 10/11 x64 with .NET Framework 4.8 recommended. Tested on one Intel UHD + RTX 4090 Laptop setup. Other combinations have limited validation. Detection uses adapter names. Multi-GPU routing is a Windows preference, with no guarantee of VRAM savings.

The app reads local process names and selected paths. It writes per-user settings under HKCU in Software\Microsoft\DirectX\UserGpuPreferences and Software\IntelRoute. Optional startup uses Software\Microsoft\Windows\CurrentVersion\Run. No telemetry, drivers or admin access. GPU Unlock, Idle Guard, Python and Strata are excluded by name/path. It does not change monitor routing, firmware, power limits or clocks.

## Build and test

Run the following in PowerShell from the source folder with the Windows .NET Framework C# compiler installed.

~~~powershell
.\build.ps1
~~~

The script builds IntelRoute.exe and tests preference changes, exclusions, override handling and restoration for all three languages under a temporary registry subkey. No external packages are required.

Independent community project. Intel and NVIDIA are trademarks of their respective owners.
