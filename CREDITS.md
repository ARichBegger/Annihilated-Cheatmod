# 致谢 (Credits)

## 社区成果参考

本项目三个 Mod 的源码为独立编写：基于对本机游戏程序集的反编译取证（ilspycmd / Cpp2IL）
与运行时数据提取（UnityPy），**未复制任何第三方 Mod 的源代码文件**。
但在工程范式与实现思路上参考了以下成果，在此致谢：

- **Brick** — github.com/BrickAZ
  《Annihilated》非官方 Mod 集合 `Annihilated-Mods` 的作者（Cup、Gallery、F9 Room Retry、
  Attack Mode Switch、Referee 等）。本项目参考了其 MelonLoader/Harmony hook 的组织范式，
  以及一键安装脚本（Install.cmd / scripts/Install-Mod.ps1）的设计思路。
  该仓库未附开源许可证，因此本项目**未复制其代码**，仅参考工程做法并显式致谢。
- **dsh** — SaveSlotUnlimiter 作者（经 Brick 授权分发改良 DLL），致谢其社区贡献。
- **LavaGang** — MelonLoader，Mod 加载框架（MIT）。
- **HarmonyLib** — 运行时补丁库。
- **Death Kumiai / Flashlight Games** — 游戏《Annihilated》的开发者与发行商。
  游戏本体、美术与文本资源不属于本项目，本项目不分发任何游戏本体文件。

## 反编译资料使用声明

开发期内部查阅了游戏程序集的字段/方法签名与本地化文本，用于确认接口事实
（如 `ExEffect.cantStealItem`、`Condition.IsBackwardPosition`、
`CustomVariableManager.SetVariableValue(string,string)`、`CurseGenerateCostPolicy.CalculateCost` 等）。
交付的 ZIP **不包含任何反编译代码或游戏本体文件**，仅含本项目的 DLL、配置、安装脚本与文档。

## 本项目

三个 Mod 由 WorkBuddy 编写，MIT 许可（见 LICENSE）。
Copyright (c) 2026 WorkBuddy。

上述致谢不构成对第三方代码的许可声明；使用第三方成果请遵循其各自条款。
