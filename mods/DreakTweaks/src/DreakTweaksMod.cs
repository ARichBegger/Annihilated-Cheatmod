using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(DreakTweaks.DreakTweaksMod), "Annihilated Dreak Tweaks", "1.0.0", "WorkBuddy")]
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

    private static readonly HashSet<IntPtr> _patched = new HashSet<IntPtr>();
    private static int _kickPatched, _backrowBypassed, _exprRewritten;
    private static bool _warned;
    private static double _nextScanAt;
    private static bool _loggedInventory;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;
        Log.Msg("[DreakTweaks] v1.0.0 initializing");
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
            if (item != null && IsKick(item)) PatchKick(item);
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
        if (!IsKick(item)) return;
        IntPtr ptr = item.Pointer;
        if (ptr == IntPtr.Zero || _patched.Contains(ptr)) return;
        _patched.Add(ptr);

        SetBase(item.actionValues, "ItemData.actionValues");
        var set = item.battleActionSetData;
        if (set != null)
        {
            SetBase(set.actionValues, "ActionSetData.actionValues");
            RewriteConditions(set);
        }
        _kickPatched++;
        Log.Msg($"[DreakTweaks] ✔ 命毁已调整: 基础值→{KickNewBase}");
    }

    private static void SetBase(Il2CppStructArray<float> arr, string label)
    {
        if (arr == null || arr.Count == 0) return;
        float old = arr[0];
        if (old > 0f && old < 30f) { arr[0] = KickNewBase; }
        Log.Msg($"[DreakTweaks]   {label}[0]: {old:0.##} → {arr[0]:0.##}");
    }

    private static void RewriteConditions(ActionSetData set)
    {
        var conds = set.exConditions;
        var calcs = set.exConditionStatusCalcs;
        if (conds == null || conds.Count == 0) return;
        for (int i = 0; i < conds.Count; i++)
        {
            if (conds[i] == Condition.IsBackwardPosition)
            {
                conds[i] = Condition.None;
                _backrowBypassed++;
                Log.Msg($"[DreakTweaks]   条件[{i}] IsBackwardPosition → None");
            }
            if (calcs != null && i < calcs.Count)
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
            if (condition == Condition.IsBackwardPosition && IsKickSet(__instance))
            {
                __result = false;
                _backrowBypassed++;
                return false;
            }
        }
        catch (Exception e) { WarnOnce(e.Message); }
        return true;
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
