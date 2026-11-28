// ============================================================
// 文件: Effects/CombatHitFeedback.cs
// 归属: 通用命中反馈层（阶段 1 承接层）
// 职责: 收口跨超能通用的受击反馈编排。子系统专属命中表现走
//       AbilitySystem.OnHit；本层不参与伤害/状态结算，纯表现，各段独立异常隔离。
// 时序: Reaction 用乘算前的早期伤害（姿态/手感）；Impact 用乘算后的最终伤害。
// ============================================================
using Code.Combat.Moves;
using Code.Data;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static class CombatHitFeedback
    {
        /// <summary>段 A：双方皆为修行者 → 身体反应（微颤/踉跄/击飞）+ 手感层（白闪/形变/顿帧）。</summary>
        public static void Reaction(Actor attacker, Actor victim, float rawDamage, bool cosmetic)
        {
            if (!cosmetic || attacker == null || victim == null) return;
            if (!(CultivationData.IsAscended(attacker) || AbilityCodexIdentity.Has(attacker))) return;
            if (!(CultivationData.IsAscended(victim) || AbilityCodexIdentity.Has(victim))) return;

            float maxHp = victim.getMaxHealth();
            try { CombatImpactPose.OnHit(victim, attacker, rawDamage, maxHp); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Impact] " + e.Message); }
            try { CombatFxFeel.OnHit(victim, attacker, rawDamage, maxHp); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] " + e.Message); }
        }

        /// <summary>段 B/C：攻击方登神 → 命中组合 + 震屏；攻击方存在 → 战斗叙事。用乘算后最终伤害。</summary>
        public static void Impact(Actor attacker, Actor victim, float finalDamage, bool cosmetic)
        {
            if (!cosmetic || attacker == null || victim == null) return;

            if (CultivationData.IsAscended(attacker))
            {
                try { CombatFxDirector.HitImpact(victim, finalDamage); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中演出失败: " + e.Message); }

                int attackerTier = CultivationData.GetRealmTier(attacker);
                try { CombatFxDirector.HitShake(finalDamage, attackerTier); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中震屏失败: " + e.Message); }
            }

            try { CombatNarrative.OnHit(attacker, victim, finalDamage); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 叙事演出失败: " + e.Message); }
        }
    }
}
