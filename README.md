# GTA6 DualSense Enhanced

[简体中文](README.zh-CN.md) · **[Download for Windows x64](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.1/gta6-dualsense-enhanced-0.9.2-win-x64.exe)** · [SHA-256](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.1/SHA256SUMS.txt)

Add gear shifts, weapon-specific triggers, footsteps and rain to **[VODKA 0.9.2](https://git.gtahub.st/skuza/vodka/releases/tag/v0.9.2)**. This unofficial patch uses VODKA’s native USB and Bluetooth support, button mapping, speaker, lights and vibration controls. Quick start keeps your input and button prompt preferences.

## Install

1. Connect your DualSense. Save your progress and close the game and VODKA.
2. Open the downloaded EXE. Drop your game folder into the window, or put the EXE beside `vodka.exe` before opening it.
3. Click **Install and play**. Next time, open **GTA6 DualSense** on your desktop.

![Install and play on Windows](docs/setup-en-US.png)

You need a working **VODKA 0.9.2 for Windows x64**. The installer checks the selected folder and a nearby VODKA folder. If yours is elsewhere, browse to `vodka.exe`. Quick play uses your existing settings and normally skips the launcher window. If startup fails, VODKA can show its troubleshooting screen.

Prefer to play later? Choose **Install only**. You can also clear the desktop shortcut option and use **Play DualSense.cmd** in the VODKA folder, or reopen this installer and click **Play**.

The installer runs offline. It checks both programs by SHA-256, saves the originals and verifies the patched pair. It leaves saves, mods, bindings, caches and settings in place. The download is unsigned and contains binary differences and installer code. Supply your own VODKA installation.

## Tune the effects

Use **F10 → Controller** for mapping. In **F10 → DualSense**, adjust the built-in strength controls first, then scroll down to the three extra groups.

| Group | What to try |
| --- | --- |
| Enhanced driving and weapons | Feel a gear change, brake fully or compare a pistol with a rifle. The weapon wheel releases the triggers on foot. |
| Footsteps | Walk from pavement onto grass. Left and right steps follow the animation, with sound as a fallback. |
| Weather | Step out from under cover in the rain. The default is **Medium**, with rain in open vehicles only. |

New installations start with gear clicks, a **0.72** impact threshold and **30 Hz** footsteps at **0.02** walking and **0.04** sprinting. Saved choices take priority, including Off. A hard bump can trigger impact feedback. Raise the threshold or set it to Off if it happens too often.

## Restore or upgrade

Close both programs and run the same installer again. Choose **Restore original** before updating VODKA. Keep `DualSense-Backup-0.9.2` until you restore. The installer refuses modified or mismatched programs.

Coming from 0.9.0? Restore with the [previous installer](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/tag/v0.9.0.1), upgrade VODKA to stock 0.9.2, then run this installer. An unedited old quick-start script is recognized automatically.

[Build and test](BUILD.md) · [Credits](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
