using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(DreakTweaks.DreakTweaksMod), "Annihilated Dreak Tweaks", "1.1.0", "WorkBuddy")]
[assembly: MelonGame(null, null)]

namespace DreakTweaks;

/// <summary>
/// 命毁(Dreak / Item.kick)调整 Mod —— 独立版
///   - 移除"后排无法使用"(Condition.IsBackwardPosition)
///   - 持有道具数限制 2+dex/10 → 10+dex/10
///   - 基础伤害 11 → 20(保留 STR 加成)
/// 只处理 resourceName=kick 的道具,不影响其他卡。
/// 反编译依据见 NOTICE.md。
/// </summary>
public sealed class DreakTweaksMod : MelonMod
{
    internal static MelonLogger.Instance Log;
    private const string KickResource = "kick";
    private const float KickNewBase = 20f;
    private const string NewExpr = "10+dex/10";

    // v1.1 前后排限制移除白名单:命毁 + 战士专有武器 + 弩/弓类。
    // 这些卡的 exConditions 含 IsBackwardPosition(28)/IsForwardPosition(27),
    // 采用与命毁相同的处理(CheckCondition 对前后排条件返回 false)。
    private static readonly HashSet<string> _positionUnlockTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "kick",                       // 命毁(后排)
        "warriorDoubleSword",         // 战士双剑
        "warriorDoubleBladeStrong",   // 战士双刃·强
        "warriorDoubleBladeMirror",   // 战士双刃·镜
        "warriorMagicSword",          // 战士魔剑
        "berserk",                    // 战士狂暴
        "heavyBowgun",                // 重弩
        "shotBow",                    // 短弓
        "hunterBow",                  // 猎弓
        "parryingDagger",             // 格挡匕首(前排)
    };
    private static readonly HashSet<IntPtr> _patched = new HashSet<IntPtr>();
    private static int _kickPatched, _backrowBypassed, _exprRewritten, _positionBypassed, _diagCount;
    private static bool _warned;
    private static double _nextScanAt;
    private static bool _loggedInventory;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;
        Log.Msg("[DreakTweaks] v1.1.0 initializing");
        Patch("Inventory.AddItem", typeof(Inventory), "AddItem",
            postfix: nameof(AddItem_Postfix), argTypes: new[] { typeof(ItemData) });
        Patch("ItemService.AddItem(string)", typeof(ItemService), "AddItem",
            postfix: nameof(AddItemByName_Postfix), argTypes: new[] { typeof(string) });
        Patch("CheckCondition", typeof(ActionSetData), "CheckCondition", prefix: nameof(CheckCondition_Prefix));
        Patch("GetConditionText", typeof(ActionSetData), "GetConditionText", prefix: nameof(GetConditionText_Prefix));
        Patch("ComputeStatusCalcOrZero", typeof(Helper), "ComputeStatusCalcOrZero", prefix: nameof(ComputeStatusCalc_Prefix));
        Log.Msg("[DreakTweaks] initialized.");
    }

    private void Patch(string label, Type type, string method, string prefix = null, string postfix = null, Type[] argTypes = null)
    {
        try
        {
            MethodInfo m = argTypes != null ? AccessTools.Method(type, method, argTypes) : AccessTools.Method(type, method);
            if (m == null) { Log.Warning($"[DreakTweaks] 方法未找到: {label}"); return; }
            HarmonyInstance.Patch(m,
                prefix != null ? new HarmonyMethod(typeof(DreakTweaksMod), prefix) : null,
                postfix != null ? new HarmonyMethod(typeof(DreakTweaksMod), postfix) : null);
            Log.Msg($"[DreakTweaks] 已挂载: {label}");
        }
        catch (Exception e) { Log.Warning($"[DreakTweaks] 挂载失败 {label}: {e.Message}"); }
    }

    private static void AddItem_Postfix(Inventory __instance, ItemData __0, int __result)
    {
        try { PatchKick(__0); } catch (Exception e) { WarnOnce(e.Message); }
    }

    private static void AddItemByName_Postfix(ItemService __instance, string itemName, int __result)
    {
        try
        {
            if (__result <= 0) return;
            var item = __instance.GetItemBySlotNumber(__result);
            // v1.1:命毁 + 前后排白名单卡都处理
            if (item != null) PatchKick(item);
        }
        catch (Exception e) { WarnOnce(e.Message); }
    }

    private static bool IsKick(ItemData item)
    {
        if (item == null) return false;
        string r = item.resourceName ?? "";
        return string.Equals(r, KickResource, StringComparison.OrdinalIgnoreCase)
            || string.Equals(r, "Item/" + KickResource, StringComparison.OrdinalIgnoreCase);
    }

    private static void PatchKick(ItemData item)
    {
        if (item == null) return;
        IntPtr ptr = item.Pointer;
        if (ptr == IntPtr.Zero || _patched.Contains(ptr)) return;
        _patched.Add(ptr);

        bool isKick = IsKick(item);
        var set = item.battleActionSetData;

        if (isKick)
        {
            SetBase(item.actionValues, "ItemData.actionValues");
            if (set != null) SetBase(set.actionValues, "ActionSetData.actionValues");
        }

        // v1.1 白名单卡:数据层移除前后排准入条件(双保险,配合 CheckCondition hook)
        if (set != null)
        {
            string setName = set.name ?? "";
            if (isKick || IsPositionUnlockTarget(setName) || IsPositionUnlockTarget(item.resourceName))
                RewriteConditions(set, isKick);
        }

        if (isKick)
        {
            _kickPatched++;
            Log.Msg($"[DreakTweaks] ✔ 命毁已调整: 基础值→{KickNewBase}");
        }
    }

    private static void SetBase(Il2CppStructArray<float> arr, string label)
    {
        if (arr == null || arr.Count == 0) return;
        float old = arr[0];
        if (old > 0f && old < 30f) { arr[0] = KickNewBase; }
        Log.Msg($"[DreakTweaks]   {label}[0]: {old:0.##} → {arr[0]:0.##}");
    }

    private static void RewriteConditions(ActionSetData set, bool isKick)
    {
        var conds = set.exConditions;
        var calcs = set.exConditionStatusCalcs;
        if (conds == null || conds.Count == 0) return;
        for (int i = 0; i < conds.Count; i++)
        {
            // v1.1:前后排准入条件(27 前排 / 28 后排)都解除
            if (conds[i] == Condition.IsBackwardPosition || conds[i] == Condition.IsForwardPosition)
            {
                Condition old = conds[i];
                conds[i] = Condition.None;
                _positionBypassed++;
                Log.Msg($"[DreakTweaks]   条件[{i}] {old} → None (set={set.name}) 第{_positionBypassed}次");
            }
            // 持有数表达式替换仅对命毁生效,不影响其他卡
            if (isKick && calcs != null && i < calcs.Count)
            {
                string calc = calcs[i];
                if (string.IsNullOrEmpty(calc)) continue;
                if (calc.IndexOf("dex/10", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string repl = RewriteExpr(calc);
                    if (repl != calc) { calcs[i] = repl; _exprRewritten++;
                        Log.Msg($"[DreakTweaks]   条件[{i}] '{calc}' → '{repl}'"); }
                }
            }
        }
    }

    private static bool CheckCondition_Prefix(ActionSetData __instance, Condition condition, ref bool __result)
    {
        try
        {
            bool isPosCond = condition == Condition.IsBackwardPosition || condition == Condition.IsForwardPosition;
            if (!isPosCond) return true;

            string name = __instance == null ? "" : (__instance.name ?? "");
            bool target = IsPositionUnlockTarget(name);

            // 诊断:前 40 次前后排判定打印卡名+条件+原结果(便于确认覆盖范围与遗漏)
            if (_diagCount < 40)
            {
                _diagCount++;
                Log.Msg($"[DreakTweaks] 前后排判定: name={name}, cond={condition}, 原结果={__result}, 白名单={target}");
            }

            if (target)
            {
                // 与命毁 v1.0 相同处理:前后排条件返回 false,解除"必须处于某排"的限制
                __result = false;
                _positionBypassed++;
                if (_positionBypassed <= 20)
                    Log.Msg($"[DreakTweaks] ✔ 解除前后排限制: {name} ({condition}) 第{_positionBypassed}次");
                return false;
            }
        }
        catch (Exception e) { WarnOnce(e.Message); }
        return true;
    }

    /// <summary>判断 ActionSetData.name 是否在前后排限制移除白名单内。</summary>
    private static bool IsPositionUnlockTarget(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        if (_positionUnlockTargets.Contains(name)) return true;
        // 兼容 Item/xxx 前缀
        if (name.StartsWith("Item/", StringComparison.OrdinalIgnoreCase))
            return _positionUnlockTargets.Contains(name.Substring(5));
        // 兼容 name 中嵌有 Card/xxx 形式
        foreach (var t in _positionUnlockTargets)
            if (name.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    private static void GetConditionText_Prefix(ActionSetData __instance, Condition condition, ref string statusCalc)
    {
        try
        {
            if (IsKickSet(__instance) && !string.IsNullOrEmpty(statusCalc)) statusCalc = RewriteExpr(statusCalc);
        }
        catch (Exception e) { WarnOnce(e.Message); }
    }

    private static void ComputeStatusCalc_Prefix(ref string expression)
    {
        try
        {
            if (!string.IsNullOrEmpty(expression))
            {
                string repl = RewriteExpr(expression);
                if (repl != expression) { expression = repl; _exprRewritten++; }
            }
        }
        catch (Exception e) { WarnOnce(e.Message); }
    }

    private static string RewriteExpr(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        return s.Replace("2+dex/10", NewExpr).Replace("2 + dex/10", NewExpr)
                .Replace("2+DEX/10", NewExpr).Replace("2 + DEX/10", NewExpr);
    }

    private static bool IsKickSet(ActionSetData set)
    {
        if (set == null) return false;
        string name = set.name ?? "";
        return string.Equals(name, KickResource, StringComparison.OrdinalIgnoreCase)
            || name.IndexOf(KickResource, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static ItemService Svc()
    {
        try { return Il2CppNaninovel.Engine.GetService<ItemService>(); } catch { return null; }
    }

    private static void WarnOnce(string msg)
    {
        Log.Warning($"[DreakTweaks] {msg}");
    }

    public override void OnUpdate()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        if (now < _nextScanAt) return;
        _nextScanAt = now + 0.5;
        try
        {
            var svc = Svc();
            if (svc == null || svc.inventory == null) return;
            var items = svc.inventory.items;
            if (items == null) return;
            for (int i = 0; i < items.Count; i++) PatchKick(items[i]);
            if (items.Count > 0 && !_loggedInventory)
            {
                _loggedInventory = true;
                Log.Msg($"[DreakTweaks] 背包已读到 {items.Count} 件,命毁修正={_kickPatched}");
            }
        }
        catch (Exception e) { WarnOnce(e.Message); }
    }
}
