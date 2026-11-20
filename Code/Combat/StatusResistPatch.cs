// ============================================================
// v0.25.97~98 定身抵抗（境界差压制）
// 原著序言无此设定，用户拍板新增：强者不被低阶单位的眩晕控死
//   —— 目标阶位 ≥ 攻击者阶位+2 → 免疫
//   —— 目标阶位 ≥ 攻击者阶位+1 → 50% 概率免疫
//   —— 同阶/被高阶攻击 → 正常受控（原版行为）
// 实现：拦截原版 addStatusEffect("stunned")；攻击者上下文由
//   AbilityStatusPatch.GetHit_Prefix 在每次 getHit 时记录（1.5s 有效）。
// ============================================================

using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Data;

namespace Code.Combat
{
    /// <summary>攻击者上下文（最近一次 getHit 来源，短时效）。
    /// v0.47.3：由 class 改为 struct——原来每次命中都 new 一个对象存进字典，高倍速下是稳定的 GC 垃圾源。</summary>
    public struct AttackerContext
    {
        public Actor Attacker;
        public float Time;
        public AttackerContext(Actor attacker, float time) { Attacker = attacker; Time = time; }
    }

    /// <summary>定身抵抗：拦截原版 addStatusEffect，按境界差免疫/半抗定身类状态（stunned/frozen）</summary>
    /// <remarks>v0.26.4：BaseSimObject.addStatusEffect 有 (string,float,bool) 与 (StatusAsset,float,bool)
    /// 两个重载，只写方法名会让 Harmony 报 "Ambiguous match" 并**整类补丁失败**（游戏日志实证）。
    /// 这里显式指定参数类型，锁定 string 重载。</remarks>
    [HarmonyPatch(typeof(BaseSimObject), "addStatusEffect", new[] { typeof(string), typeof(float), typeof(bool) })]
    public static class StatusResistPatch
    {
        internal static readonly Dictionary<Actor, AttackerContext> _lastAttacker = new Dictionary<Actor, AttackerContext>();

        /// <summary>记录最近攻击者（getHit 时调用）</summary>
        public static void RecordAttacker(Actor victim, Actor attacker)
        {
            if (victim == null || attacker == null) return;
            _lastAttacker[victim] = new AttackerContext(attacker, Time.unscaledTime);
        }

        [HarmonyPrefix]
        public static bool Prefix(BaseSimObject __instance, string pID, float pOverrideTimer, bool pColorEffect)
        {
            if (pID == null) return true;
            // v0.25.98 只拦定身类硬控制（眩晕/冻结/束缚/石化/睡眠等全部归到这俩状态 id）：
            //   stunned ← Stun/Knockback/Gravity/Petrify/Sleep/Fear/风雷土；frozen ← Slow/Frost/Frostbite/Entangle/TimeSlow/水
            //   ds_rooted ← 模组自定义结根，走同一套境界差抵抗
            bool isControl = pID == Code.Core.DSStatusManager.STATUS_ROOTED
                || pID.IndexOf("stun", StringComparison.OrdinalIgnoreCase) >= 0
                || pID.IndexOf("frozen", StringComparison.OrdinalIgnoreCase) >= 0;
            if (!isControl) return true;
            Actor victim = __instance as Actor;
            if (victim == null) return true;

            if (!_lastAttacker.TryGetValue(victim, out var ctx)) return true;   // 无攻击者上下文（原版/环境眩晕）放行
            if (Time.unscaledTime - ctx.Time > 1.5f) { _lastAttacker.Remove(victim); return true; }

            Actor attacker = ctx.Attacker;
            if (attacker == null) return true;
            int atk = CultivationData.GetRealmTier(attacker);
            int def = CultivationData.GetRealmTier(victim);

            if (def >= atk + 2) return false;                                  // 免疫（强者不被低阶眩晕）
            if (def >= atk + 1 && UnityEngine.Random.value < 0.5f) return false; // 半抗（50% 免疫）
            return true;                                                       // 正常受控
        }
    }
}
