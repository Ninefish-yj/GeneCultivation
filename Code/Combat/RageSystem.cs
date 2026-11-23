// ============================================================
// 文件: Code/Combat/RageSystem.cs
// 职责: 普攻信号的两个消费方（都在 attackMeleeAction / attackRangeAction 的 Postfix 里）：
//   1. CombatBrain.OnNormalAttack —— 招式层：打中这一下，顺势接一招（v0.59.29）
//   2. RageSystem.OnNormalAttack  —— 怒气层：攒怒，满怒释放当前图鉴超能
// 设计: 取代原先"定时扫描自动施法"。技能只在单位真的打出普攻时触发，
//       不再出现行军/待机时全图乱放技能。
// ============================================================

using System;
using Code.Data;
using Code.Realm;
using HarmonyLib;

namespace Code.Combat
{
    public static class RageSystem
    {
        /// <summary>怒气上限。</summary>
        public const float MaxRage = 100f;

        /// <summary>每次普通攻击命中积累的怒气（约 4 次普攻放一次超能）。</summary>
        private const float GainPerAttack = 25f;

        /// <summary>脱战多久后开始衰减（秒）。</summary>
        private const float IdleBeforeDecay = 6f;

        /// <summary>脱战衰减速度（点/秒）。</summary>
        private const float DecayPerSecond = 8f;

        /// <summary>普通攻击命中后调用：积怒，满怒释放图鉴超能。</summary>
        public static void OnNormalAttack(Actor pAttacker, Actor pTarget)
        {
            try
            {
                if (pAttacker == null || !pAttacker.isAlive()) return;
                if (pTarget == null || !pTarget.isAlive()) return;
                if (CultivationData.GetRealmTier(pAttacker) <= 0) return;

                // 只有绑定了图鉴超能的修行者才积怒
                ProtoSkill skill = PrototypeSkillTable.ForActor(pAttacker);
                if (skill == null) return;

                float now = UnityEngine.Time.realtimeSinceStartup;
                float rage = Current(pAttacker, now) + GainPerAttack;
                if (rage < MaxRage)
                {
                    CultivationData.SetRage(pAttacker, rage, now);
                    return;
                }

                // 满怒：顺带这一击把超能放出去；失败（如气血不足付不起代价）
                // 则把怒气留在满值，下一次普攻继续尝试。
                string reason;
                bool ok = PrototypeSkillTable.CastSpecific(pAttacker, skill, pTarget, out reason);
                CultivationData.SetRage(pAttacker, ok ? 0f : MaxRage, now);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[怒气] " + e.Message);
            }
        }

        /// <summary>读取当前怒气（含脱战自动衰减，不写回数据）。</summary>
        public static float Current(Actor pActor, float pNow)
        {
            float value = CultivationData.GetRage(pActor);
            if (value <= 0f) return 0f;
            float idle = pNow - CultivationData.GetRageTime(pActor);
            if (idle > IdleBeforeDecay)
                value -= (idle - IdleBeforeDecay) * DecayPerSecond;
            if (value < 0f) value = 0f;
            else if (value > MaxRage) value = MaxRage;
            return value;
        }
    }

    /// <summary>远程普攻命中后：先接招式，再积怒。</summary>
    [HarmonyPatch(typeof(CombatActionLibrary), "attackRangeAction")]
    public static class RageRangeAttackHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            Actor attacker = SimObjectAccess.GetActor(pData.initiator);
            Actor target = pData.target as Actor;
            Code.Combat.AI.CombatBrain.OnNormalAttack(attacker, target);   // v0.59.29 招式挂普攻
            RageSystem.OnNormalAttack(attacker, target);
        }
    }

    /// <summary>近战普攻命中后：先接招式，再积怒。</summary>
    [HarmonyPatch(typeof(CombatActionLibrary), "attackMeleeAction")]
    public static class RageMeleeAttackHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            Actor attacker = SimObjectAccess.GetActor(pData.initiator);
            Actor target = pData.target as Actor;
            Code.Combat.AI.CombatBrain.OnNormalAttack(attacker, target);   // v0.59.29 招式挂普攻
            RageSystem.OnNormalAttack(attacker, target);
        }
    }
}
