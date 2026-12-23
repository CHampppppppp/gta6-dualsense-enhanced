# GTA6 DualSense Enhanced

[English](README.md) · [下载 Windows 安装器](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.0.1/gta6-dualsense-enhanced-0.9.0-win-x64.exe) · [校验值](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.0.1/SHA256SUMS.txt)

适用于 **VODKA 官方版 0.9.0 · Windows x64** 的非官方手柄补丁。支持增强自适应扳机、路面和雨滴触觉、换挡反馈，以及手柄扬声器。建议先用 USB 连接，蓝牙高清触觉仍在实验中。

## 快速开始

1. 保存进度，关闭游戏和启动器。保留原来的 VODKA 文件夹。
2. 把安装器放到 `vodka.exe` 旁边运行，或把 VODKA 文件夹拖进安装窗口，点 **安装增强版**。
3. 接上手柄，在启动器里点 **开始游戏**。以后直接双击同目录的 **`Play DualSense.cmd`**。

快速启动会固定显示 PS 按键图标、开启增强扳机，输入设为“自动”时优先使用原生手柄输入。手动选了 SDL 仍会用 SDL。直接打开原启动器时，按键提示沿用之前的设置。

- 在 **F10 → Triggers / DualSense** 调整扳机、脚步、换挡和雨滴反馈。
- 在启动器 **设置 → 控制 → 手柄** 按需开启手柄扬声器、警用电台或蓝牙高清触觉。

## 恢复原版

关闭游戏和启动器，再运行同一安装器，点 **恢复原版**。更新 VODKA 前请先恢复原版。恢复前请保留 `DualSense-Backup-0.9.0` 备份目录。

如果提示版本不匹配，请检查所选文件夹中是否有未经修改的官方版 `vodka.exe` 和 `vodka-launcher.exe`。已经在用其他整合版的玩家请另选一份原版安装目录。

安装器离线运行，校验并备份原版运行程序和启动器，匹配后才应用差分补丁。存档、键位、画质、缓存和 MOD 不变。安装包不含游戏本体或完整 VODKA 程序。

[编译与测试](BUILD.md) · [作者与来源](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
