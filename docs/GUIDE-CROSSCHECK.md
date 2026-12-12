# Steam 指南交叉复核报告

日期：2026-12-12 · 资料源：Steam 创意工坊指南 "Bestiary, Drops & Gear, or Hold My Sword, Mage"
（id=3843528973，作者 Hollow Caldera，https://steamcommunity.com/sharedfiles/filedetails/?id=3843528973）

## 复核结论速览

| 复核项 | 结论 | 对 Mod 的影响 |
| --- | --- | --- |
| 夺取/致命机制 | 指南确认：Break 模式下命中攻击条**橙色区段**才能 Steal/Lethal | ✅ 印证崩溃诊断（概率模式跳过 QTE → 夺取卡死）正确 |
| Steal 武器清单 | 指南列出 22+ 把标 (Steal) 的武器 | ⚠️ 多数原生就能夺取（不带 cantStealItem），无需 mod |
| 前后排使用限制 | 指南**未发现**任何"只能前排/后排使用"的武器 | ⚠️ 我推测的战士/弩白名单缺乏证据，待诊断日志确认 |
| StealUnlock 白名单 | busteredSword / muramasa 是仅有的"带 cantStealItem + stealWeaponOnKill"卡 | ✅ 当前白名单正确且完整 |

## 一、夺取机制（印证崩溃诊断）

指南术语表原文要点：

- **Balance Break**：敌人 balance 条清零，进入可 Lethal Strike 或 Steal 的状态。
- **Lethal Strike / Steal**：由 Dreak 或 Steal Weapon 在 Break 模式下发动，**必须命中攻击条橙色区段**。
- **Steal Weapon**：能夺取/致命的武器，Break 模式下卡牌上显示红色圆环标记。

这与 `docs/CRASH-ANALYSIS.md` 的结论完全一致：夺取依赖 QTE 判定条的实际点击，
PerfectAttack 概率模式跳过 QTE 会破坏该流程。**规避方式不变：夺取时切 QTE 模式（mode=0）。**

## 二、Steal 武器与 cantStealItem 的关系

指南标 (Steal) 的武器（映射 resourceName 后），交叉核对游戏配置：

**带 cantStealItem 且带 stealWeaponOnKill（需要 mod 解除）—— 仅 2 把：**
- `busteredSword` 杂种剑（Bastard Sword）
- `muramasa` 村正

**带 cantStealItem 但带 canStealWithoutBreaking（机制特殊，不能简单解除）—— 3 把：**
- `warriorDoubleSword` / `warriorDoubleBladeMirror` / `warriorDoubleBladeStrong`（战士双刃系）

**指南标 (Steal) 但配置不带 cantStealItem（原生就能夺取，无需 mod）：**
- `ironSword`、`stiletto`、`blackKnightSword`、`brokenDish`、`poisonFang`、`poleSpear`、
  `maidDrop`、`butlerDrop`、`wyvernWing`、`bloodyWeapon`、`bombStone`、`dollHand`、`katana` 等

> 注：指南里的 Club 标 Steal，但游戏配置里 `club` 带 cantStealItem 且无 stealWeaponOnKill，
> 两处数据出现位置不同（可能在敌人掉落脚本段），静态解析无法完全对应，暂不纳入白名单。

**结论**：StealUnlock v1.1 默认白名单（busteredSword、muramasa）是正确且完整的。

## 三、前后排限制（存疑，待运行时验证）

指南中唯一涉及站位的武器描述是 **Spear**：
> "If in the front row, attacks backline enemies (ignores Cover on the enemy)."

这是**正向效果**（前排时攻击后排敌人），不是"无法使用"的限制。指南**没有**发现类似
"only usable in front/back row"的武器限制。

游戏配置里 `Condition.IsForwardPosition(27)` / `IsBackwardPosition(28)` 的本地化文本是
"处于前排时：" / "处于后排时："——它们是效果的前置条件描述。命毁 kick 的 exConditions
含 28，其 hook（返回 false）已验证能让命毁在后排使用。

**因此 DreakTweaks v1.1 扩展的战士/弩白名单属于推测性覆盖**，缺乏指南证据支持。
为验证，v1.1 加入了诊断日志（前 40 次前后排判定打印 `name/cond/原结果/白名单`）。
请用户跑一局后提供日志：

- 若日志显示战士卡/弩的 name 命中白名单且行为正确 → 覆盖有效；
- 若某卡仍受限 → 按其真实 name 加入白名单；
- 若发现白名单卡的前排增强效果消失（误伤） → 从白名单移除该卡。

## 四、待办

- [ ] 用户提供 DreakTweaks 诊断日志，确认战士/弩白名单的实际覆盖与误伤情况
- [ ] 根据日志精确调整 `_positionUnlockTargets`（当前在源码中硬编码，可改为主机配置文件）
- [ ] 确认是否把白名单改为可配置（避免每次改卡都要重新编译）
