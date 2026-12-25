# GTA6 DualSense Enhanced

[English](README.md) · **[下载 v0.9.2.2 Windows x64 安装器](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.2/gta6-dualsense-enhanced-0.9.2-win-x64.exe)** · [SHA-256 校验值](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/download/v0.9.2.2/SHA256SUMS.txt)

在原来的游戏里体验换挡顿挫、不同枪械的扳机反馈、左右脚步和雨滴触觉。**安装一次，以后照常启动游戏。**

## 三步安装

1. 确认已能用 **VODKA 0.9.2 · Windows x64** 运行游戏。保存进度，关闭游戏和 VODKA。
2. 打开下载的 EXE。将游戏文件夹拖入安装向导，或点 **选择文件夹**，选中含有 `vodka.exe` 的目录。
3. 核对位置，首次安装点 **安装增强功能**。已装 v0.9.2.1 的用户保留原来的 `DualSense-Backup-0.9.2` 文件夹，直接点 **更新增强功能**。点 **完成** 后，照常启动游戏。

![确认已有的安装位置](docs/setup-zh-CN.png)

安装向导使用系统语言显示中文或英文。它会离线校验和备份现有的两个 VODKA 程序，在原位置应用补丁并复核。无需额外启动器、脚本或后台工具。存档、MOD、按键、缓存、快捷方式和设置保持原样。

安装包未签名，仅包含安装工具和二进制差异，需自备匹配的 VODKA 官方版。已安装其他补丁或使用自编译版本时，程序校验可能无法通过。

## 手柄扬声器

通话时移动鼠标或按键盘，对方的声音会留在手柄上。按键提示、震动和扳机仍跟随当前操作设备。附近警车的对讲声留在游戏环境里，直接收听的警用电台仍可通过手柄播放。

打开 **F10 → DualSense → Sound and light**，可分别设置 **Controller phone and GPS**（电话和导航）和 **Controller cop scanner**（警用电台）。只用键鼠时，连接着的手柄也可能继续出声。想让声音回到电脑，把 **Controller speaker** 设为 **Off**。给手柄插上耳机、将手柄扬声器静音、断开手柄或换用另一只手柄时，也会回到主音频输出。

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

还在用 0.9.0 增强版？先用[旧安装器](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/tag/v0.9.0.1)恢复原版，再把 VODKA 升至官方 0.9.2，最后装新版补丁。

[编译与测试](BUILD.md) · [作者与来源](CREDITS.md) · [GPL-3.0-or-later](LICENSE)
