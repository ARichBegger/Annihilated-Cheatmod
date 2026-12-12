<div align="center">

# Annihilated 道具调整 Mod 合集

**《勇者小队全灭了》非官方 Mod · 基于 MelonLoader + HarmonyLib**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![MelonLoader](https://img.shields.io/badge/MelonLoader-0.7.3-orange.svg)](https://github.com/LavaGang/MelonLoader)
[![Game Build](https://img.shields.io/badge/Steam%20Build-26845264-green.svg)](https://store.steampowered.com/app/2638080/Annihilated/)
[![Mods](https://img.shields.io/badge/Mods-3-purple.svg)](#-三个独立-Mod)

[简体中文](README.md) · [English](README.en.md)

</div>

> 原合并版已拆分为 **三个完全独立的 Mod**，按需安装即可。
> 每个 Mod 都自带一键安装脚本，自动寻找游戏目录、备份旧 DLL。

## 📦 三个独立 Mod

| Mod | 功能 | 下载 |
| --- | --- | --- |
| **命毁调整**<br>`Dreak Tweaks` v1.1 | 命毁：后排限制移除、持有数上限放宽、伤害 11→20；**另移除战士专有武器/弩弓类的前后排限制**（白名单） | [ZIP](mods/DreakTweaks/dist/Annihilated-DreakTweaks.zip) · [说明](mods/DreakTweaks/README.md) |
| **夺取限制移除**<br>`Steal Unlock` v1.1 | 移除指定卡牌的「无法夺取武器 / 无法致命」(`cantStealItem`) 限制；默认解除杂种剑、村正 | [ZIP](mods/StealUnlock/dist/Annihilated-StealUnlock.zip) · [说明](mods/StealUnlock/README.md) |
| **诅咒只增不减**<br>`Curse Free` | 诅咒消耗 = 0：休息点、诅咒生成、重抽等所有 `curse-=N` 扣减全部拦截 | [ZIP](mods/CurseFree/dist/Annihilated-CurseFree.zip) · [说明](mods/CurseFree/README.md) |

> 💡 也可从 [Releases](https://github.com/ARichBegger/Annihilated-Cheatmod/releases) 页面下载（推荐）。

## 🚀 快速安装

1. 下载需要的 `dist/*.zip` 并**完整解压**。
2. 双击 `Install.bat` —— 自动查找游戏目录、备份旧 DLL、安装新 DLL。
   - 也可把游戏文件夹或 `Annihilated.exe` 拖到 `.bat` 上以指定目录。
3. 启动游戏，查看 `MelonLoader/Latest.log`，搜索对应日志标签确认生效：
   `DreakTweaks` / `StealUnlock` / `CurseFree`。

**手动安装**：把 ZIP 内 `Mods/` 下的 DLL 复制到游戏 `Mods/` 目录。

**前置要求**：MelonLoader 0.7.3 · **目标版本**：Steam Build 26845264。

> ⚠️ 请勿与旧合并版 `AnnihilatedItemTweaks.dll` 同时安装，避免重复 hook。

## ⚠️ 重要说明

- **Steal Unlock** v1.1 默认解除杂种剑（`busteredSword`）和村正（`muramasa`）的限制——它们底层带 `stealWeaponOnKill`，支持夺取。详见 [其说明](mods/StealUnlock/README.md)：
  - 切勿把召唤卡加入白名单 —— 会导致攻击条不生成、战斗卡死。
  - 无限次数剑（`soldierSword` / `heroSword` / `heroSwordUbau`）底层攻击条无夺取区段，不支持解除，已被硬性排除。
  - 配置文件的 `Unlock=` 用于在内置默认之外**追加**卡牌。
- **Curse Free** 只拦截诅咒减少，诅咒获取（碎武器、亡语等）照常生效。
- 🚨 **夺取武器时崩溃？** 若使用 PerfectAttack 且处于概率模式（mode=1），跳过 QTE 会与游戏夺取流程冲突导致卡死。夺取时请切回 QTE 模式（mode=0）。详见 [崩溃诊断报告](docs/CRASH-ANALYSIS.md) 与 [Steam 指南交叉复核](docs/GUIDE-CROSSCHECK.md)。

## 🔨 从源码构建

每个 Mod 有独立的 `src/*.csproj`。修改顶部 `GameDir` 为游戏目录，或命令行传入：

```bash
dotnet build mods/DreakTweaks/src/AnnihilatedDreakTweaks.csproj -c Release -p:GameDir="D:/Games/Annihilated"
```

需要 .NET SDK 6.0。

## 📁 目录结构

```
.
├── README.md            # 本文档（中文）
├── README.en.md         # English
├── CREDITS.md           # 致谢与协议声明
├── LICENSE              # MIT
├── docs/CHANGELOG.md    # 变更记录
└── mods/
    ├── DreakTweaks/     # 命毁调整
    ├── StealUnlock/     # 夺取限制移除
    └── CurseFree/       # 诅咒只增不减
        ├── src/         # 源码 + csproj
        ├── dist/        # 一键安装包 ZIP
        ├── README.md    # 功能说明
        ├── NOTICE.md    # 致谢与反编译声明
        └── Install.bat  # 一键安装脚本
```

## 🙏 致谢与协议

详见 [CREDITS.md](CREDITS.md) 及各 Mod 的 `NOTICE.md`。源码采用 [MIT 许可](LICENSE)。
本项目为非官方 Mod，与游戏开发者及发行商无关联。

<div align="center">

如果这些 Mod 对你有帮助，欢迎点一个 ⭐

</div>
