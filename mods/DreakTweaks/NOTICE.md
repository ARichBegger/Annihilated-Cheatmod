# 致谢与声明 (NOTICE)

## 本 Mod 的代码来源

本 Mod（Annihilated Dreak Tweaks）的源码为独立编写：基于对本机游戏程序集的
反编译取证（ilspycmd / Cpp2IL）与运行时数据提取（UnityPy），不复制任何第三方
Mod 的源代码文件。

## 参考与致谢

在设计与实现过程中，参考了以下社区成果的思路与范式，在此致谢：

- **Brick**（github.com/BrickAZ）— 《Annihilated》非官方 Mod 集合
  `Annihilated-Mods` 的作者。本 Mod 的 MelonLoader/Harmony hook 组织方式、
  一键安装脚本（Install.bat）的结构设计参考了该仓库 `scripts/Install-Mod.ps1`
  与 `Install.cmd` 的做法。该仓库未附开源许可证，因此本项目**未复制其代码**，
  仅参考其工程范式并显式致谢。
- **LavaGang** — MelonLoader（Mod 加载框架），MIT 许可。
- **HarmonyLib** — 运行时补丁库。
- **Death Kumiai / Flashlight Games** — 游戏《Annihilated》(命毁的"命毁/Dreak"
  即出自该作) 的开发者与发行商。游戏本体资源不属于本项目。

## 反编译资料使用声明

本 Mod 开发期内部查阅了游戏程序集的字段/方法签名与本地化文本，用于确认接口事实。
交付包（ZIP）**不包含任何反编译代码或游戏本体文件**，仅含本 Mod 的 DLL、配置、
安装脚本与文档。反编译资料只在本地开发期使用，不随 Mod 分发。

## 许可证

本 Mod 源码采用 MIT 许可证（见仓库根目录 LICENSE），Copyright (c) 2026 WorkBuddy。
上述致谢不构成本项目对第三方代码的许可声明；使用第三方成果请遵循其各自条款。
