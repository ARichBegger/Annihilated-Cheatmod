using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppNaninovel;
using MelonLoader;

[assembly: MelonInfo(typeof(CurseFree.CurseFreeMod), "Annihilated Curse Free", "1.0.0", "WorkBuddy")]
[assembly: MelonGame(null, null)]

namespace CurseFree;

/// <summary>
/// 诅咒消耗 = 0 —— 独立版。
/// 拦截 Naninovel 变量写入:curse(余额)减少时保持原值,诅咒只增不减。
/// 覆盖休息点(@set curse-=reduceCurse)、诅咒生成、重抽等所有消耗路径。
/// 不动 curseCount(累计获得数),诅咒增加不受影响。
/// 反编译依据见 NOTICE.md。
/// </summary>
public sealed class CurseFreeMod : MelonMod
{
    internal static MelonLogger.Instance Log;
    private const string CurseVar = "curse";
    private static int _blocked;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;
        Log.Msg("[CurseFree] v1.0.0 initializing");
        Patch("SetVariableValue", typeof(CustomVariableManager), "SetVariableValue",
            prefix: nameof(SetVariableValue_Prefix), argTypes: new[] { typeof(string), typeof(string) });
        Patch("CalculateCost", typeof(CurseGenerateCostPolicy), "CalculateCost",
            prefix: nameof(CalculateCost_Prefix));
        Log.Msg("[CurseFree] initialized.");
    }

    private void Patch(string label, Type type, string method, string prefix, Type[] argTypes = null)
    {
        try
        {
            MethodInfo m = argTypes != null ? AccessTools.Method(type, method, argTypes) : AccessTools.Method(type, method);
            if (m == null) { Log.Warning($"[CurseFree] 方法未找到: {label}"); return; }
            HarmonyInstance.Patch(m, prefix: new HarmonyMethod(typeof(CurseFreeMod), prefix));
        }
        catch (Exception e) { Log.Warning($"[CurseFree] 挂载失败 {label}: {e.Message}"); }
    }

    /// <summary>curse 减少时保持原值;增加/addCurse 不拦。</summary>
    private static void SetVariableValue_Prefix(string name, ref string value)
    {
        try
        {
            if (string.IsNullOrEmpty(name) || name != CurseVar) return;
            if (!double.TryParse(value, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double newVal)) return;
            var vars = Engine.GetService<ICustomVariableManager>();
            if (vars == null) return;
            string curStr = vars.GetVariableValue(CurseVar);
            if (string.IsNullOrEmpty(curStr)) return;
            if (!double.TryParse(curStr, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double curVal)) return;
            if (newVal < curVal)
            {
                value = curStr;
                _blocked++;
                if (_blocked <= 10 || _blocked % 25 == 0)
                    Log.Msg($"[CurseFree] 诅咒扣减拦截: {curVal:0.##}→{newVal:0.##},保持 {curVal:0.##} (第{_blocked}次)");
            }
        }
        catch (Exception e) { Log.Warning($"[CurseFree] {e.Message}"); }
    }

    /// <summary>诅咒生成 UI 显示成本 → 0。</summary>
    private static bool CalculateCost_Prefix(ref int __result)
    {
        __result = 0;
        return false;
    }
}
