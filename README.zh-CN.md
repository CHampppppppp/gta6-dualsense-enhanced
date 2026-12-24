# GTA6 DualSense Enhanced

[English](README.md) · **[下载 Windows x64 安装器](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.1/gta6-dualsense-enhanced-0.9.2-win-x64.exe)** · [SHA-256 校验值](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.1/SHA256SUMS.txt)

给 **[VODKA 0.9.2](https://git.gtahub.st/skuza/vodka/releases/tag/v0.9.2)** 增加换挡顿挫、不同枪械的扳机反馈、左右脚步和雨滴触觉。这个非官方补丁沿用官方的 USB 和蓝牙连接、改键、扬声器、灯光与震动设置。快速启动会保留你的输入方式和按键图标偏好。

## 三步安装

1. 连上 DualSense，保存进度，关闭游戏和 VODKA。
2. 打开下载的 EXE，把游戏文件夹拖进窗口。也可以先把 EXE 放到 `vodka.exe` 旁边再打开。
3. 点 **安装并开始游戏**。以后双击桌面的 **GTA6 DualSense** 就能直接玩。

![Windows 一键安装界面](docs/setup-zh-CN.png)

需要已有能运行游戏的 **Windows x64 官方版 VODKA 0.9.2**。工具会查找当前目录和游戏旁边的 VODKA 文件夹。装在其他地方时，点「选择文件」找到 `vodka.exe`。正常启动会沿用原配置并跳过启动器窗口。启动失败时，VODKA 可能打开界面提示原因。

想稍后再玩，可以点 **仅安装**。如果不想创建桌面图标，取消勾选后可用 VODKA 目录里的 **Play DualSense.cmd**，也可以再次打开安装器，选择已有安装并点 **开始游戏**。

安装器离线运行，先用 SHA-256 校验两个程序，再备份原文件、应用补丁并复核。存档、MOD、按键、缓存和设置都会保留。安装包未签名，仅包含安装工具和二进制差异，需自备对应的官方版。

## 怎么调手感

**F10 → Controller** 负责改键。打开 **F10 → DualSense**，先调官方的震动、扳机力度，再往下找到三个增强分组。

| 分组 | 体验方法 |
| --- | --- |
| Enhanced driving and weapons | 开车感受换挡和刹车踩到底的反馈，再比较手枪和步枪。步行打开武器轮盘时会释放扳机。 |
| Footsteps | 从人行道走到草地，感受脚步软硬和左右交替。优先跟随动作，缺少动作数据时用脚步声辅助判断。 |
| Weather | 下雨时从屋檐下走到室外。雨滴默认中等强度，车内只对敞开式载具生效。 |

首次使用默认开启换挡顿挫，碰撞阈值为 **0.72**。脚步频率为 **30 Hz**，步行强度 **0.02**，冲刺强度 **0.04**。之前保存的设置优先，包括手动关闭的项目。路面剧烈颠簸也可能触发碰撞反馈，太频繁时可以调高阈值或关闭。

## 恢复与更新

先关闭游戏和启动器，再用同一安装器点 **恢复原版**，然后再升级 VODKA。恢复前请保留 `DualSense-Backup-0.9.2`。如果程序被其他补丁改过，安装器会停止安装。

还在用 0.9.0 增强版？先用[旧安装器](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/tag/v0.9.0.1)恢复原版，再把 VODKA 升至官方 0.9.2，最后装新版补丁。未修改过的旧快速启动脚本会自动迁移。

[编译与测试](BUILD.md) · [作者与来源](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
