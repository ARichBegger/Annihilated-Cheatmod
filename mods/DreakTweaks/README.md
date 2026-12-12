# Annihilated Dreak Tweaks（命毁调整）

《勇者小队全灭了》(Annihilated) 的独立道具 Mod，基于 MelonLoader + HarmonyLib。
可与其他 Mod 共存；只新增 `Mods/` 下的 DLL，不改游戏本体文件。

## 功能

1. 移除"处于后排时无法使用"——命毁在后排也能用。
2. "持有道具数不超过 2+DEX/10" → "10+DEX/10"，上限大幅放宽。
3. 基础伤害 11 → 20，保留 STR 加成（显示为 20(STR+1.5)）。

只作用于命毁（resourceName=kick），不影响其他任何卡牌。

## 验证日志

`MelonLoader/Latest.log` 搜索 `DreakTweaks`：

- `命毁已调整` — 数据修改生效
- `条件[0] IsBackwardPosition → None` — 后排限制移除
- `条件[N] '2+dex/10' → '10+dex/10'` — 持有数限制放宽

## 安装

**一键安装：** 解压 ZIP 后双击 `Install.bat`（会自动查找游戏目录、备份旧 DLL、复制新 DLL）。
也可以把 `.bat` 拖到游戏文件夹/`Annihilated.exe` 上以指定目录。

**手动安装：** 把 `Mods/AnnihilatedDreakTweaks.dll` 复制到游戏的 `Mods/` 目录。

前置：MelonLoader 0.7.3（游戏已装可跳过）。目标游戏：Steam Build 26845264。

## 卸载

删除游戏 `Mods/AnnihilatedDreakTweaks.dll` 即可。若安装时备份过旧版（`AnnihilatedDreakTweaks.dll.bak`），可恢复它。

## 从源码构建

需要 .NET SDK 6.0，编辑 `src/Annihilated*.csproj` 顶部的 `GameDir` 为你的游戏目录，
然后 `dotnet build -c Release`。也可用 `dotnet build -c Release -p:GameDir="你的路径"`。

## 致谢与许可证

见同目录 `NOTICE.md`（原作者致谢与反编译资料声明）与仓库根目录 `LICENSE`（MIT）。
