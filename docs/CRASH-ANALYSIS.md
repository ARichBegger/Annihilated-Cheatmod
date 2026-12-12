# 夺取武器崩溃 / 限制未解除 —— 诊断报告

日期：2026-12-12 · 基于 MelonLoader/Latest.log（12:59 崩溃现场）+ 反编译取证

## 结论速览

| 现象 | 根因 | 归属 |
| --- | --- | --- |
| 杂种剑等卡"无法夺取/致命"限制未解除 | 用户运行的是**旧合并版 v1.6**，其 F2 白名单为空（上一版因无限次数剑底层不支持而全部清空，误伤了底层支持的卡） | 本项目已修复：Steal Unlock v1.1 默认白名单加入杂种剑、村正 |
| 合成卡夺取敌人武器时卡死/崩溃 | **PerfectAttack 概率模式（mode=1）**跳过 QTE，与游戏夺取流程依赖的黄色判定条点击冲突 | 非本项目冲突；属 PerfectAttack 使用方式问题 |

## 一、为什么杂种剑的限制没解除

### 现场日志证据
```
[ItemTweaks] v1.6.0 initializing
[WARNING] 忽略配置中的无限次数剑 'soldierSword' ...
[WARNING] 忽略配置中的无限次数剑 'heroSword' ...
[WARNING] 忽略配置中的无限次数剑 'heroSwordUbau' ...
[ItemTweaks] 夺取限制移除白名单:            ← 空！
```
v1.6 的白名单是空的，所以它**不会移除任何卡**的限制——包括杂种剑。这是上一版为了避免召唤卡卡死而"一刀切清空"的副作用。

### 反编译取证（startupdata 道具配置串）
- `busteredSword`（杂种剑）：`cantStealItem, stealWeaponOnKill` → **底层支持夺取**
- `muramasa`（村正）：`cantStealItem, stealWeaponOnKill` → **底层支持夺取**
- `heavyBowgun` 等：`cantStealItem` 但**无** `stealWeaponOnKill` → 不支持
- 无限次数剑 `soldierSword`/`heroSword`/`heroSwordUbau`：攻击条 `[[0,1,1,#5BC3E6]]` 单段普通条 → 不支持

### 修复
Steal Unlock v1.1 把杂种剑、村正加入**内置默认白名单**（底层确认安全），配置文件的 `Unlock=` 用于追加更多卡。

> 注意：用户当前游戏装的是合并版 `AnnihilatedItemTweaks.dll`（v1.6），
> 需要改装拆分版的 Steal Unlock v1.1 才能生效，或把这两张卡加进合并版 cfg 的 `StealUnlock=` 行。

## 二、夺取武器崩溃的真正原因

### 现场日志证据
```
[PerfectAttack] 概率模式(mode=1):跳过 QTE,由 IsHit 保证命中   ← 关键！
[PerfectAttack] PreferSpecialSection=True
...
[PerfectAttack] 概率判定#60 → 强制命中                        ← 崩溃前最后一条
```
加载的 Mod：AttackModeSwitch / EnemyIntent / **ItemTweaks** / **PerfectAttack** / **BonfireFusion**。

### 反编译取证：夺取流程完全依赖 QTE 判定条
游戏脚本（Naninovel）：
```
@set tempCanStealEnemyWeapon = actionCountTemp < GetSectionDataLength()
    && sectionEffectEligibleAction && CanUseAttackSectionAction(...) && ...
@summonAttackBar waitMode:"startAndWaitForStealHover" clickCount:1 stopPositionsVarName:"stopPositions"
@set tempHeroRoute5StealHit = GetSectionDataLength()>0
    && GetSectionOptionValueAtPosByType(0,"StealWeapon")>0
```
夺取判定依赖：
1. `GetSectionDataLength()` —— 玩家**实际点中的区段数据**；
2. `startAndWaitForStealHover` —— 等待玩家悬停到黄色夺取判定条。

### 冲突链
PerfectAttack 概率模式下 `IsHit_Prefix` 无条件 `__result = true` 并跳过原判定，
OnUpdate 里 `if (mode == "1") { ...; return; }` —— **完全不模拟 QTE 点击**。
于是：

- 概率模式 → 无真实区段点击 → `GetSectionDataLength()` 为 0 / 状态不一致
- 夺取流程 `startAndWaitForStealHover` 等待一个永远不会来的悬停/点击
- 状态机悬挂 → 卡死 / 崩溃

### 排除项：不是 ItemTweaks × BonfireFusion 冲突
- BonfireFusion 只 hook `ItemService.GetMatchingReinforceDataForDungeon` 与 `HasMatchingReinforceTargetForDungeon`，
  与 ItemTweaks 的 hook（AddItem / CheckCondition / SetVariableValue / GenerateBattleDescription 等）**无重叠**。
- ItemTweaks 的 F2 在 v1.6 白名单为空，**根本没有改动任何卡**，不可能是崩溃触发点。
- 崩溃前最后一条日志来自 PerfectAttack，与 ItemTweaks 无关。

### 规避 / 修复建议
1. **立即可用**：需要夺取敌人武器时，用 AttackModeSwitch 把攻击模式切回 **QTE 模式（mode=0）**；概率模式只用于普通攻击。
2. **代码层修复（需用户确认）**：修改 PerfectAttack，让 `IsHit_Prefix` 在检测到当前攻击条含 `StealWeapon` 区段时不强制跳过 QTE，或让概率模式也为夺取条模拟一次点击。这属于 PerfectAttack Mod 的改动，不在本项目范围。
3. 不建议在概率模式下使用任何"用后销毁夺取牌"（杂种剑、村正、命毁等）。

## 证据索引

- `MelonLoader/Latest.log`：Mod 加载列表、v1.6 白名单为空、概率模式日志、崩溃前最后记录
- startupdata 道具配置串：`busteredSword`/`muramasa`/`heavyBowgun` 的 exEffect 组合
- Naninovel 脚本：`tempCanStealEnemyWeapon`、`startAndWaitForStealHover`、`tempHeroRoute5StealHit`
- 参考代码：`PerfectAttackMod.cs` 的 `IsHit_Prefix`、`Tick()`、`PickBestPoint`、`IsSpecialSection`
- `BonfireFusion/OfferPatch.cs`、`RestMenuPatch.cs`：hook 目标（无重叠）
