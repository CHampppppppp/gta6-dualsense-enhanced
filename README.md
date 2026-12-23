# GTA6 DualSense Enhanced

[中文说明](README.zh-CN.md) · [Download the Windows installer](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.0.1/gta6-dualsense-enhanced-0.9.0-win-x64.exe) · [Checksums](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.0.1/SHA256SUMS.txt)

An unofficial controller patch for **VODKA 0.9.0 · Windows x64**. Adds enhanced adaptive triggers, surface and rain feedback, gear clicks, and optional controller audio. USB is recommended. Bluetooth HD haptics are experimental.

## Quick start

1. Save your progress and close both the game and launcher. Keep your original VODKA installation.
2. Run the installer next to `vodka.exe`, or drag your VODKA folder onto its window. Click **Install enhanced**.
3. Connect a DualSense and click **Play**. Next time, double-click **`Play DualSense.cmd`** in the same folder.

The quick start uses PlayStation icons and enhanced triggers. It prefers native input on **Auto** and respects an explicit **SDL** choice. Opening the launcher normally keeps your usual button prompts.

| To adjust | Open |
| --- | --- |
| Trigger feel and environmental effects | **F10 → Triggers** or **DualSense** |
| Controller speaker, police radio or Bluetooth HD | Launcher **Settings → Controls → Controller** |

## Restore or update

Close the game and launcher, then run the same installer again. Choose **Restore original** before updating VODKA. Keep the `DualSense-Backup-0.9.0` folder until you restore. A version mismatch stops the install. For a custom build, select a separate stock 0.9.0 installation instead.

The installer runs offline. It checks the original launcher and runtime by SHA-256, backs up both, and verifies both patched files. Your saves, bindings, settings, caches and mods stay in place. The download contains binary differences and installer code. Bring your own matching official installation.

[Build and test](BUILD.md) · [Authors and sources](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
