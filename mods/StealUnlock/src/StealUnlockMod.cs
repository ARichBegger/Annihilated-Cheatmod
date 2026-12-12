using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(StealUnlock.StealUnlockMod), "Annihilated Steal Unlock", "1.1.0", "WorkBuddy")]
[assembly: MelonGame(null, null)]

namespace StealUnlock;

/// <summary>
/// 移除"无法夺取武器/无法致命"(ExEffect cantStealItem)限制 —— 独立版。
/// 仅对配置白名单中的卡牌生效,默认空(不移除任何卡的限制)。
///
/// 重要:绝不能全局移除 —— 召唤卡依赖 cantStealItem 走正常流程,误删会卡死。
/// 无限次数剑(士兵剑/勇者剑)底层攻击条无夺取区段,不支持解除,硬性排除。
/// 反编译依据见 NOTICE.md。
/// </summary>
public sealed class StealUnlockMod : MelonMod
{
    internal static MelonLogger.Instance Log;
    private const string CfgFile = "AnnihilatedStealUnlock.cfg";

    // 硬性排除:底层攻击条为 [[0,1,1,#5BC3E6]] 单段普通条,无 StealWeapon 区段
    private static readonly HashSet<string> _excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "soldierSword", "heroSword", "heroSwordUbau"
    };
    // 内置默认白名单(v1.1):反编译确认这些卡同时带 cantStealItem + stealWeaponOnKill,
    // 底层支持"用后销毁夺取牌"流程,解除限制是安全的。
    // - busteredSword 杂种剑: cantStealItem, stealWeaponOnKill
    // - muramasa     村正:   cantStealItem, stealWeaponOnKill
    // 无限次数剑仍在 _excluded 中硬性排除。
    private static readonly HashSet<string> _whitelist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "busteredSword", "muramasa"
    };
    private static readonly HashSet<IntPtr> _patched = new HashSet<IntPtr>();
    private static int _unlocked, _descStripped;
    private static double _nextScanAt;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;
        Log.Msg("[StealUnlock] v1.1.0 initializing");
        LoadConfig();
        Patch("Inventory.AddItem", typeof(Inventory), "AddItem",
            postfix: nameof(AddItem_Postfix), argTypes: new[] { typeof(ItemData) });
        Patch("ItemService.AddItem(string)", typeof(ItemService), "AddItem",
            postfix: nameof(AddItemByName_Postfix), argTypes: new[] { typeof(string) });
        Patch("GenerateBattleDescription(1)", typeof(ItemService), "GenerateBattleDescriptionFromItemData",
            postfix: nameof(FilterDesc_Postfix), argTypes: new[] { typeof(ItemData) });
        Patch("GenerateBattleDescription(2)", typeof(ItemService), "GenerateBattleDescriptionFromItemData",
            postfix: nameof(FilterDesc2_Postfix), argTypes: new[] { typeof(ItemData), typeof(string) });
        Patch("RefreshDynamicItemPresentation", typeof(BattleItemCommandDisplay), "RefreshDynamicItemPresentation",
            prefix: nameof(RefreshCard_Prefix), argTypes: new[] { typeof(ItemData) });
        Log.Msg($"[StealUnlock] initialized. 白名单={(_whitelist.Count > 0 ? string.Join(",", _whitelist) : "(空)")}");
    }

    private void Patch(string label, Type type, string method, string prefix = null, string postfix = null, Type[] argTypes = null)
    {
        try
        {
            MethodInfo m = argTypes != null ? AccessTools.Method(type, method, argTypes) : AccessTools.Method(type, method);
            if (m == null) { Log.Warning($"[StealUnlock] 方法未找到: {label}"); return; }
            HarmonyInstance.Patch(m,
                prefix != null ? new HarmonyMethod(typeof(StealUnlockMod), prefix) : null,
                postfix != null ? new HarmonyMethod(typeof(StealUnlockMod), postfix) : null);
        }
        catch (Exception e) { Log.Warning($"[StealUnlock] 挂载失败 {label}: {e.Message}"); }
    }

    private void LoadConfig()
    {
        try
        {
            string gameDir = Path.GetDirectoryName(Application.dataPath);
            string path = Path.Combine(gameDir, "Mods", CfgFile);
            if (!File.Exists(path))
            {
                File.WriteAllText(path,
                    "# Annihilated Steal Unlock v1.1 配置\n" +
                    "# 在内置默认白名单之外,追加要移除\"无法夺取武器/无法致命\"限制的卡牌 resourceName(逗号分隔)\n" +
                    "# 内置默认(底层确认支持夺取): busteredSword 杂种剑, muramasa 村正\n" +
                    "# 警告:不要加入召唤卡(会卡死),也不要加入无限次数剑(底层不支持)。\n" +
                    "# 只加入同时带 stealWeaponOnKill 的\"用后销毁夺取牌\"。\n" +
                    "Unlock=\n", System.Text.Encoding.UTF8);
                Log.Msg($"[StealUnlock] 已生成配置: {path}");
            }
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq < 0 || !string.Equals(line.Substring(0, eq).Trim(), "Unlock", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (string n in line.Substring(eq + 1).Split(','))
                {
                    string t = n.Trim();
                    if (t.Length == 0) continue;
                    if (_excluded.Contains(t)) { Log.Warning($"[StealUnlock] 忽略不支持的无限次数剑 '{t}'"); continue; }
                    _whitelist.Add(t);
                }
            }
        }
        catch (Exception e) { Log.Warning($"[StealUnlock] 配置读取失败: {e.Message}"); }
    }

    private static bool IsTarget(ItemData item)
    {
        if (item == null) return false;
        string r = item.resourceName ?? "";
        if (_excluded.Contains(r)) return false;
        if (_whitelist.Contains(r)) return true;
        if (r.StartsWith("Item/", StringComparison.OrdinalIgnoreCase))
        {
            string bare = r.Substring(5);
            return !_excluded.Contains(bare) && _whitelist.Contains(bare);
        }
        return false;
    }

    private static void AddItem_Postfix(Inventory __instance, ItemData __0, int __result) => TryPatch(__0);
    private static void AddItemByName_Postfix(ItemService __instance, string itemName, int __result)
    {
        if (__result <= 0) return;
        try { TryPatch(__instance.GetItemBySlotNumber(__result)); } catch { }
    }
    private static void RefreshCard_Prefix(ItemData presentationItem) => TryPatch(presentationItem);

    private static void TryPatch(ItemData item)
    {
        if (!IsTarget(item)) return;
        IntPtr ptr = item.Pointer;
        if (ptr == IntPtr.Zero || _patched.Contains(ptr)) return;
        _patched.Add(ptr);
        var set = item.battleActionSetData;
        if (set == null) return;
        RemoveExEffect(set, "cantStealItem");
    }

    private static void RemoveExEffect(ActionSetData set, string effect)
    {
        var arr = set.exEffects;
        if (arr == null || arr.Count == 0) return;
        var list = new List<string>();
        for (int i = 0; i < arr.Count; i++)
            if (!string.Equals(arr[i], effect, StringComparison.OrdinalIgnoreCase)) list.Add(arr[i]);
        if (list.Count == arr.Count) return;
        set.exEffects = new Il2CppStringArray(list.ToArray());
        _unlocked++;
        Log.Msg($"[StealUnlock] 已移除限制: {effect} (第{_unlocked}次)");
    }

    private static void FilterDesc_Postfix(ItemData data, ref string __result)
    {
        if (IsTarget(data)) __result = Strip(__result);
    }
    private static void FilterDesc2_Postfix(ItemData data, string activeCharacter, ref string __result)
    {
        if (IsTarget(data)) __result = Strip(__result);
    }
    private static string Strip(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var kept = new List<string>();
        foreach (string line in s.Replace("\r\n", "\n").Split('\n'))
        {
            string low = line.ToLowerInvariant();
            if (low.Contains("无法夺取武器") || low.Contains("无法致命") ||
                low.Contains("cannot seize weapons") || low.Contains("cannot crit") ||
                line.Contains("武器奪取") || line.Contains("致命不可"))
            { _descStripped++; continue; }
            kept.Add(line);
        }
        return string.Join("\n", kept);
    }

    public override void OnUpdate()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        if (now < _nextScanAt) return;
        _nextScanAt = now + 0.5;
        if (_whitelist.Count == 0) return; // 白名单空则不做任何扫描
        try
        {
            var svc = Il2CppNaninovel.Engine.GetService<ItemService>();
            if (svc == null || svc.inventory == null || svc.inventory.items == null) return;
            var items = svc.inventory.items;
            for (int i = 0; i < items.Count; i++) TryPatch(items[i]);
        }
        catch { }
    }
}
