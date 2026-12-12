# Annihilated Curse Free（诅咒只增不减）

《勇者小队全灭了》(Annihilated) 的独立道具 Mod，基于 MelonLoader + HarmonyLib。
可与其他 Mod 共存；只新增 `Mods/` 下的 DLL，不改游戏本体文件。

## 功能

诅咒消耗 = 0：所有诅咒减少都被拦截，诅咒只增不减。

- 覆盖休息点治疗/强化、诅咒生成、重抽等所有 `@set curse-=N` 消耗路径。
- 诅咒的"获得"逻辑不变（碎武器、亡语等照常 +诅咒）。
- 不修改累计获得数 curseCount。

无需配置，装上即生效。

## 验证日志

`MelonLoader/Latest.log` 搜索 `CurseFree`：

- `诅咒扣减拦截: A→B,保持 A` — 拦截生效

## 安装

**一键安装：** 解压 ZIP 后双击 `Install.bat`（会自动查找游戏目录、备份旧 DLL、复制新 DLL）。
也可以把 `.bat` 拖到游戏文件夹/`Annihilated.exe` 上以指定目录。

**手动安装：** 把 `Mods/AnnihilatedCurseFree.dll` 复制到游戏的 `Mods/` 目录。

前置：MelonLoader 0.7.3（游戏已装可跳过）。目标游戏：Steam Build 26845264。

## 卸载

删除游戏 `Mods/AnnihilatedCurseFree.dll` 即可。若安装时备份过旧版（`AnnihilatedCurseFree.dll.bak`），可恢复它。

## 从源码构建

需要 .NET SDK 6.0，编辑 `src/Annihilated*.csproj` 顶部的 `GameDir` 为你的游戏目录，
然后 `dotnet build -c Release`。也可用 `dotnet build -c Release -p:GameDir="你的路径"`。

## 致谢与许可证

见同目录 `NOTICE.md`（原作者致谢与反编译资料声明）与仓库根目录 `LICENSE`（MIT）。
