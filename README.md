# GTA6 DualSense Enhanced

[简体中文](README.zh-CN.md) · **[Download v0.9.2.2 for Windows x64](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.2/gta6-dualsense-enhanced-0.9.2-win-x64.exe)** · [SHA-256](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.2/SHA256SUMS.txt)

Feel gear shifts, weapon-specific triggers, footsteps and rain through your DualSense. **Install once, then start your game as usual.**

## Install

1. Start with a working **VODKA 0.9.2 installation on Windows x64**. Save your progress and close the game and VODKA.
2. Run the EXE linked above. Drop your game folder into the wizard or click **Browse** and select the folder containing `vodka.exe`.
3. Check the folder and click **Install enhancement**. If you already have v0.9.2.1, click **Update enhancement** instead. Keep the original `DualSense-Backup-0.9.2` folder. Click **Finish** and use your usual shortcut.

![Confirm the existing installation](docs/setup-en-US.png)

The English and Chinese wizard verifies both original programs by SHA-256, backs them up and patches them in place. You keep your existing launch paths, settings, saves, mods, bindings and caches. No extra launcher, startup script or background utility is required.

The unsigned installer works offline and contains binary differences and installer code. Supply your own matching VODKA installation. Other patches or custom builds may fail the version check.

## Controller audio

Moving the mouse or pressing a key during a call keeps the caller on your DualSense. Prompts still switch, and haptics and triggers still follow the active input. Nearby police radios stay in the game world. The direct scanner feed can still play through the controller.

Use **F10 → DualSense → Sound and light** to adjust **Controller phone and GPS** and **Controller cop scanner** separately. With the speaker enabled, audio can remain on a connected pad even during keyboard play. To send everything to the main output, set **Controller speaker** to **Off**. Plugging headphones into the pad, muting its speaker, disconnecting it or using another controller also returns these sounds to the main output.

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

Coming from 0.9.0? Restore with the [previous installer](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/tag/v0.9.0.1), upgrade VODKA to stock 0.9.2, then run this installer.

[Build and test](BUILD.md) · [Credits](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
