# 变更记录

## Dreak Tweaks v1.1.0 (2026-12-12) — 扩展前后排限制移除

用户反馈：命毁修改似乎没生效；战士专有卡、弩类武器也有类似前后排限制。

日志取证：三个 Mod 均正常加载，CurseFree 生效；命毁修正=0 是因该局背包无命毁卡
（命毁走敌人夺取掉落路径）。DreakTweaks 挂载成功但不打印成功日志，无法从旧日志确认。

改动：
- 前后排限制移除从"仅命毁 kick"扩展为**白名单**：
  战士双剑/双刃/魔剑/狂暴、重弩/短弓/猎弓、格挡匕首、命毁。
  同时处理 IsBackwardPosition(28) 与 IsForwardPosition(27)。
- CheckCondition hook 对白名单卡返回 false（沿用命毁已验证的处理）；
  数据层 RewriteConditions 也移除白名单卡 exConditions 中的前后排条件（双保险）。
  持有数表达式 2+dex/10→10+dex/10 仍仅限命毁。
- 新增诊断日志：前 40 次前后排判定打印 `name/cond/原结果/白名单`，
  便于确认覆盖范围；若某卡仍受限，可按日志里的 name 加入白名单。
- Patch 成功时打印"已挂载"日志，便于确认 hook 生效。

注意：前后排条件(27/28)语义可能是"必须处于某排才能用"，本次沿用命毁已验证的
返回 false 处理；若实测某卡行为异常，请按诊断日志反馈卡名以便精确调整。

## Steal Unlock v1.1.0 (2026-12-12) — 补充默认白名单

用户实测：杂种剑（busteredSword）等卡牌的"无法夺取/致命"限制未解除。

根因：v1.0 默认白名单为空（因无限次数剑底层不支持，上一版全部清空），
但杂种剑等**底层支持夺取**的卡也被一并漏掉了。

反编译取证（startupdata 道具配置串）：

- `busteredSword`（杂种剑）：`cantStealItem, stealWeaponOnKill` —— 支持夺取 ✓
- `muramasa`（村正）：`cantStealItem, stealWeaponOnKill` —— 支持夺取 ✓
- `heavyBowgun` 等：`cantStealItem` 但无 `stealWeaponOnKill` —— 不支持 ✗

修复：StealUnlock 内置默认白名单加入 `busteredSword`、`muramasa`（配置文件可继续追加）。
无限次数剑仍硬性排除。Dreak Tweaks / Curse Free 不受影响。

> 另注：用户报告的"合成卡夺取武器时崩溃"经取证与本项目无关——是 PerfectAttack
> 概率模式（跳过 QTE）与游戏夺取流程（`startAndWaitForStealHover` 等待 QTE 区段点击）
> 的冲突。详见交付说明。

## v1.6.0 (2026-12-12) — 移除无限次数剑的解除限制 + 开源整理

用户反馈:士兵剑/勇者剑这类无限次数卡底层不支持解除限制。

反编译取证:
- `heroSword` / `soldierSword` 的攻击条配置为 `[[0,1,1,#5BC3E6]]` —— 纯蓝色单段普通条,
  底层没有 StealWeapon(夺取)区段,也没有"用后销毁"机制。
- 原生夺取/致命流程要求"敌人破防 + 用后销毁牌 + 黄色判定条",这几把剑不满足。
  仅移除 cantStealItem 标记无法让它们进入该流程;强改需重构攻击条配置 + 销毁逻辑,风险大。

改动:
- F2 白名单默认清空(v1.5 预设的三把无限次数剑移除)。
- 新增硬排除 IsInfiniteSword():soldierSword/heroSword/heroSwordUbau 即使配置文件误加也会被忽略,
  避免再次出现无效解除或卡死风险。
- 配置文件生成内容改为默认空 + 风险警告。
- 清理 v1.3/v1.4 遗留死代码(6 个未使用的 hook 方法/字段)与无用 using。
- 整理 GitHub 开源仓库结构(README/LICENSE/.gitignore/src/Mods/docs)。

保留:F1 命毁调整、F3 诅咒只增不减(均已实测稳定)。

## v1.5.0 (2026-12-12) — 修复召唤卡卡死回归(收窄作用域)
------------------------------------------------------
严重回归:用户实测使用召唤类卡牌(summonPaint)时游戏不生成 QTE 判定条、
卡死在战斗中。无 ERROR 日志。

根因:v1.4 的 cantStealItem 移除是全局的 —— PatchItem 对每张扫描/入包的卡
都执行 RemoveExEffect(item,"cantStealItem"),加上全局判定 hook。召唤卡依赖
cantStealItem 走自己的正常流程(不该生成攻击条),限制被删后被误判为可夺取牌,
进入夺取流程却不生成判定条 → 卡死。

修复(全部收窄到白名单):
1. 撤销全局判定 hook:FindExEffectIndex、HasExEffectWithCondition 不再注册。
2. 数据层 RemoveExEffect 仅在 IsStealUnlockTarget(item) 为真时调用。
3. 白名单默认:soldierSword / heroSword / heroSwordUbau(用户点名的剑)。
4. 新增配置 Mods\AnnihilatedItemTweaks.cfg 的 StealUnlock= 行,可逗号分隔扩展。
5. 描述层过滤 hook 改为接收 ItemData,只对白名单卡过滤。
6. 保留:命毁调整、诅咒拦截、命毁条件替换(均严格限定 kick/精确表达式,安全)。

验证:召唤卡应恢复正常工作;士兵剑/勇者剑仍无"无法夺取/致命"限制。

v1.4.0 (2026-12-12) — 基于用户机制说明的核心修复
--------------------------------------------------
用户补充机制:常规夺取/致命牌 = 用后销毁牌,敌人破防后打出出现黄色判定条,
QTE 命中 → 夺取敌人武器 + 致命 + 自身销毁 + 获得掉落。
结论:cantStealItem 效果的本质是禁止卡牌进入该原生流程,不是简单删除文本。

根因(v1.3 未生效):之前只改了 exEffects 数据数组和描述层,
但游戏判定走的是 ActionSetData.FindExEffectIndex(CallerCount=12) 这个
底层查询入口;数据 clone + 判定缓存导致战斗卡牌仍被判定为"有 cantStealItem"。

核心修复:hook FindExEffectIndex(string),对 "cantStealItem" 返回 -1
(表示"没有该效果")。这是判定层全局 hook,对所有战斗卡牌(含背包 clone)生效,
让带限制的卡进入原生"用后销毁夺取牌"流程。

保留:v1.3 的描述层过滤、手牌卡数据 patch、区段诊断日志。
未加 canStealItem() 强制 true:其 CallerCount=2 语义可能是"能否被敌人夺取"的
被动属性,强制会有副作用;遵循"不臆造 API"原则,先看 FindExEffectIndex 实测效果。

待验证:带 cantStealItem 的∞武器(士兵剑/勇者剑)在敌人破防时是否出现黄色判定条、
能否夺取+致命;∞武器是否按原生 useLimit 逻辑销毁。

v1.3.0 (2026-12-12) — cantStealItem 未生效返工
------------------------------------------------
用户实测:命毁/诅咒 OK,但无法夺取/致命效果未移除。
日志:仅 ironJunk exEffect 被移除;描述过滤 hook 从未触发。

根因:
- 描述真正由 ItemService.GenerateBattleDescriptionFromItemData 生成,
  之前 hook 的 ItemCustomFunctions.GetItemBattleDescriptionBy* 是转发层,未被调用。
- 士兵剑/勇者剑作为战斗卡牌存在,其 ItemData 是背包实例的 clone,
  背包扫描改不到;需按显示实例(手牌 target)修改。
- GetExEffectDescription 是效果描述逐条文本来源,也需过滤。

修复:
- 新增 hook:ItemService.GenerateBattleDescriptionFromItemData(3 重载中的前 2 个)
  + ActionSetData.GetExEffectDescription 的 postfix 描述过滤。
- 新增 hook:BattleItemCommandDisplay.RefreshDynamicItemPresentation(ItemData)
  prefix,对手牌卡牌 target 调用 PatchItem(覆盖所有战斗卡牌)。
- 新增诊断:AttackBar.AddColorSectionsFromString(string) prefix 打印前 12 条
  攻击条真实区段字符串,确认夺取/致命区段格式,供下一版精确注入。

注意:撤销了 HasCriticalSections/CanGenerateEnemyStealSections 的强制返回 true
(那是查询方法,强制会误导 UI 且可能与 barSetting 不一致)。

v1.2.0 (2026-12-12) — 用户实测反馈三处修正
--------------------------------------------
1) 命毁不在初始背包:实为敌人夺取掉落物,脚本走
   @set enemyStealItem=GetEnemyStealItem(...)
   @set addItem=enemyStealItem → ItemService.AddItem(string)
   新增该入口 hook + 持续扫描 + AddItem(ItemData) 三条覆盖。

2) 休息点消耗 7 点诅咒未拦截:休息点走 @set curse-=reduceCurse,
   与 CurseGenerateCostPolicy 无关。改为 hook
   CustomVariableManager.SetVariableValue(string,string),
   curse 变小时保持原值;覆盖休息点/生成/重抽/回退全部消耗路径。
   仅拦截 curse 余额,不动 curseCount;诅咒增加不受影响。

3) 士兵剑描述仍带无法夺取/必杀:描述从 exEffects 动态生成,
   v1.0 扫描失效导致从未移除。v1.2 加描述层 postfix 过滤中/英/日三语条目。

v1.1.0 (2026-12-12)
-------------------
修复首版未生效:
- 根因:补扫只在启动后2秒执行一次,那时背包为空;之后不再扫描,
  导致命毁/夺取限制从未被修改(日志:命毁修正=0,移除夺取限制=0)。
- 修复:改为每0.5秒持续扫描 inventory.items + stuckItems(幂等去重);
  新增首次读到背包诊断日志;resourceName 兼容 kick 与 Item/kick。
- 用户实测反馈:mod 加载与 6 个 hook 均正常,但无修改记录。

Annihilated Item Tweaks — 变更记录
==================================

v1.0.0 (2026-12-12)
-------------------
首版,三块功能:

F1 命毁(kick):
- 移除后排无法使用(Condition.IsBackwardPosition → None)
- 持有道具数限制 2+dex/10 → 10+dex/10
- 基础伤害 11 → 20(仅当原值 0~30,保留 STR 加成)

F2 全局移除 cantStealItem:
- 从所有道具 exEffects 剔除 "cantStealItem"
- 判定层 HasExEffectWithCondition 对该效果返回 false
- 效果:所有武器可夺取武器、可致命

F3 诅咒生成成本 → 0:
- hook CurseGenerateCostPolicy.CalculateCost → __result=0
- 用户裁决:只改消耗成本,不改诅咒获得/扣减逻辑

用户裁决记录(2026-12-12):
- 命毁伤害:基础值改 20 保留加成
- cantStealItem:全局移除
- 诅咒:只把消耗成本改 0

反编译依据:
- ExEffect.cs:23 cantStealItem=23
- Condition.cs:28 IsBackwardPosition / :46 OnItemLowerOrEqualX
- ActionSetData.cs: actionValues/exEffects/exConditions/CheckCondition
- CurseGenerateCostPolicy.cs:137 CalculateCost(int,int)
- ItemData/Inventory/ItemService 字段签名来自运行时 dll 反编译
- 命毁 resourceName=kick / 配置含 "2+dex/10" 来自 resources.assets 与
  startupdata bundle 的数据提取(UnityPy)

待真机验证:
- 命毁基础值字段位置(ItemData.actionValues vs ActionSetData.actionValues)
- 诅咒扣款是否完全走 CalculateCost
- cantStealItem 移除后"可致命"是否自然恢复
