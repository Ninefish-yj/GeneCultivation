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
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Code.Data;

namespace Code.Combat
{
    /// <summary>攻击者上下文（最近一次 getHit 来源，短时效）。
    /// v0.51：改为 ConditionalWeakTable 的引用值，避免死亡单位被字典强引用而无法回收。</summary>
    public sealed class AttackerContext
    {
        public Actor Attacker;
        public float Time;
        public AttackerContext() { }
        public AttackerContext(Actor attacker, float time) { Attacker = attacker; Time = time; }
    }

    /// <summary>定身抵抗：拦截原版 addStatusEffect，按境界差免疫/半抗定身类状态（stunned/frozen/ds_rooted）</summary>
    /// <remarks>v0.26.4：BaseSimObject.addStatusEffect 有 (string,float,bool) 与 (StatusAsset,float,bool)
    /// 两个重载，只写方法名会让 Harmony 报 "Ambiguous match" 并**整类补丁失败**（游戏日志实证）。
    /// 这里显式指定参数类型，锁定 string 重载。</remarks>
    [HarmonyPatch(typeof(BaseSimObject), "addStatusEffect", new[] { typeof(string), typeof(float), typeof(bool) })]
    public static class StatusResistPatch
    {
        internal static readonly ConditionalWeakTable<Actor, AttackerContext> _lastAttacker =
            new ConditionalWeakTable<Actor, AttackerContext>();

        private sealed class PowerSnapshot
        {
            public float Power;
            public float Time;
            public PowerSnapshot() { }
        }

        private static readonly ConditionalWeakTable<Actor, PowerSnapshot> _powerCache =
            new ConditionalWeakTable<Actor, PowerSnapshot>();
        private const float PowerCacheSeconds = 2f;

        /// <summary>战力缓存：硬控判定可能每秒触发多次，2 秒内复用同一结果。</summary>
        private static float GetPower(Actor actor)
        {
            PowerSnapshot snap = _powerCache.GetOrCreateValue(actor);
            float now = Time.unscaledTime;
            if (snap.Time <= 0f || now - snap.Time > PowerCacheSeconds)
            {
                snap.Power = CombatPowerCalculator.Calculate(actor);
                snap.Time = now;
            }
            return snap.Power;
        }

        /// <summary>记录最近攻击者（getHit / AOE 硬控前调用）</summary>
        public static void RecordAttacker(Actor victim, Actor attacker)
        {
            if (victim == null || attacker == null) return;
            AttackerContext ctx = _lastAttacker.GetOrCreateValue(victim);
            ctx.Attacker = attacker;
            ctx.Time = Time.unscaledTime;
        }

        [HarmonyPrefix]
        public static bool Prefix(BaseSimObject __instance, string pID, float pOverrideTimer, bool pColorEffect)
        {
            if (!IsControlStatus(pID)) return true;
            Actor victim = __instance as Actor;
            if (victim == null) return true;

            if (!_lastAttacker.TryGetValue(victim, out var ctx)) return true;   // 无攻击者上下文（原版/环境眩晕）放行
            if (Time.unscaledTime - ctx.Time > 1.5f) { _lastAttacker.Remove(victim); return true; }

            return !ShouldResist(ctx.Attacker, victim);
        }

        /// <summary>是否为硬控状态（眩晕/冻结/木缚）。</summary>
        internal static bool IsControlStatus(string pID)
        {
            if (string.IsNullOrEmpty(pID)) return false;
            return pID == Code.Core.DSStatusManager.STATUS_ROOTED
                || pID.IndexOf("stun", StringComparison.OrdinalIgnoreCase) >= 0
                || pID.IndexOf("frozen", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// 境界差抵抗：高两阶免疫，高一阶 50% 免疫。
        /// 目标没有境界但属性极高时（原版巨兽/神兽/基因改造体），用战力比兜底，
        /// 避免“无境界”被当成 0 阶而遭低阶单位无限定身。
        /// </summary>
        internal static bool ShouldResist(Actor attacker, Actor victim)
        {
            if (attacker == null || victim == null) return false;
            int atk = CultivationData.GetRealmTier(attacker);
            int def = CultivationData.GetRealmTier(victim);
            if (def >= atk + 2) return true;
            if (def >= atk + 1) return UnityEngine.Random.value < 0.5f;

            // 无境界目标 vs 0/1 阶施法者：按战力补一层抵抗。
            // 2 阶以上仍以境界为准，避免高阶修士被原版高属性单位反压。
            if (def <= 0 && atk <= 1)
            {
                float attackPower = GetPower(attacker);
                float victimPower = GetPower(victim);
                if (attackPower > 1f && victimPower > 1f)
                {
                    if (victimPower >= attackPower * 3f) return true;
                    if (victimPower >= attackPower * 1.8f) return UnityEngine.Random.value < 0.5f;
                }
            }
            return false;
        }
    }
}
