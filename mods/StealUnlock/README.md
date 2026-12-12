# Annihilated Steal Unlock（夺取限制移除）

《勇者小队全灭了》(Annihilated) 的独立道具 Mod，基于 MelonLoader + HarmonyLib。
可与其他 Mod 共存；只新增 `Mods/` 下的 DLL，不改游戏本体文件。

## 功能

移除指定卡牌的"无法夺取武器/无法致命"(cantStealItem)限制。

**v1.1 内置默认白名单**（反编译确认这些卡同时带 `cantStealItem` + `stealWeaponOnKill`，
底层支持"用后销毁夺取牌"流程，解除安全）：

| resourceName | 名称 |
| --- | --- |
| `busteredSword` | 杂种剑（Bastard Sword） |
| `muramasa` | 村正 |

## 配置

首次运行会在 `Mods/AnnihilatedStealUnlock.cfg` 生成配置：

```ini
Unlock=
```

`Unlock=` 用于在**内置默认之外追加**更多卡牌的 resourceName，逗号分隔。留空即只用内置默认。

**重要警告：**
- 不要把召唤卡加入列表 —— 它们依赖该限制走正常流程，误删会导致攻击条不生成、战斗卡死。
- 无限次数剑（士兵剑 soldierSword / 勇者剑 heroSword、heroSwordUbau）底层攻击条
  没有夺取区段，不支持解除，已被硬性排除（即使填进配置也会被忽略）。
- 只加入你确认过、带 cantStealItem 且属于"用后销毁类"的武器。

## 验证日志

`MelonLoader/Latest.log` 搜索 `StealUnlock`：

- `已生成配置` — 首次运行
- `已移除限制: cantStealItem` — 对白名单卡生效
- `忽略不支持的无限次数剑` — 配置误填了不支持的卡

## 安装

**一键安装：** 解压 ZIP 后双击 `Install.bat`（会自动查找游戏目录、备份旧 DLL、复制新 DLL）。
也可以把 `.bat` 拖到游戏文件夹/`Annihilated.exe` 上以指定目录。

**手动安装：** 把 `Mods/AnnihilatedStealUnlock.dll` 复制到游戏的 `Mods/` 目录。

前置：MelonLoader 0.7.3（游戏已装可跳过）。目标游戏：Steam Build 26845264。

## 卸载

删除游戏 `Mods/AnnihilatedStealUnlock.dll` 即可。若安装时备份过旧版（`AnnihilatedStealUnlock.dll.bak`），可恢复它。

## 从源码构建

需要 .NET SDK 6.0，编辑 `src/Annihilated*.csproj` 顶部的 `GameDir` 为你的游戏目录，
然后 `dotnet build -c Release`。也可用 `dotnet build -c Release -p:GameDir="你的路径"`。

## 致谢与许可证

见同目录 `NOTICE.md`（原作者致谢与反编译资料声明）与仓库根目录 `LICENSE`（MIT）。
