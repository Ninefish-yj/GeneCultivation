// ============================================================
// 文件: AbilityCodexEffect.cs
// 职责: 图鉴超能的玩法执行层——按每条超能自己的字段结算伤害/治疗/状态/地形，
//       并在施法时真实支付代价（AbilityCostEngine），播放独立演出（AbilityCodexFx）。
// 说明: 不再查 MainTag/SubTag；一条超能 = 一套独立参数。
// ============================================================

using Code.Combat;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexEffect
    {
        /// <summary>图鉴技能 Id 前缀：cx_ + sprite_NNN</summary>
        public const string SkillPrefix = "cx_";

        public static bool IsCodexSkill(string pId)
        {
            return !string.IsNullOrEmpty(pId) && pId.StartsWith(SkillPrefix);
        }

        /// <summary>从技能 Id 取回图鉴条目；非图鉴技能返回 null。</summary>
        public static AbilityCodexEntry EntryOf(ProtoSkill pSkill)
        {
            if (pSkill == null || !IsCodexSkill(pSkill.Id)) return null;
            return AbilityCodexDb.Get(pSkill.Id.Substring(SkillPrefix.Length));
        }

        public static bool Cast(Actor pCaster, ProtoSkill pSkill, out string pReason)
        {
            return Cast(pCaster, pSkill, null, out pReason);
        }

        /// <summary>释放一条图鉴超能：代价 → 演出 → 玩法结算。</summary>
        public static bool Cast(Actor pCaster, ProtoSkill pSkill, Actor pPreferredTarget, out string pReason)
        {
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (pSkill == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            AbilityCodexEntry e = EntryOf(pSkill);
            if (e == null) { pReason = "图鉴条目缺失"; return false; }

            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) { pReason = "尚未踏入修行"; return false; }

            // 气血代价的自保线：代价再真实，也不让单位把自己一次性抽死
            float hpCost = HealthCostRatio(e);
            if (hpCost > 0f && pCaster.getHealthRatio() <= hpCost + 0.12f)
            { pReason = "气血不足，无法支付代价"; return false; }

            // 代价先付：代价不是文案，必须在效果之前落到血量/状态上。
            AbilityCostEngine.Pay(pCaster, e);

            Actor target = pPreferredTarget;
            if (target == null || target == pCaster || !target.isAlive())
                target = pCaster.attack_target as Actor;
            if (target == null || target == pCaster || !target.isAlive()) target = null;

            // 自身向的能力以自己为圆心（治疗/护盾/增益/功能），其余落在目标或身前
            bool selfCentered = e.EffectKind == AbilityEffectKind.Heal
                || e.EffectKind == AbilityEffectKind.Shield
                || e.EffectKind == AbilityEffectKind.Buff
                || e.EffectKind == AbilityEffectKind.Utility;

            Vector2 center = selfCentered
                ? pCaster.current_position
                : target != null
                    ? target.current_position + new Vector2(0f, 0.35f)
                    : pCaster.current_position + new Vector2(1f, 0.2f);

            AbilityCodexFx.Play(pCaster, center, e, target);
            Execute(pCaster, target, center, e);
            return true;
        }

        /// <summary>该条目会真实扣除的最大生命比例（非气血代价返回 0）。</summary>
        private static float HealthCostRatio(AbilityCodexEntry pEntry)
        {
            switch (pEntry.CostKind)
            {
                case AbilityCostKind.Health:
                case AbilityCostKind.Blood:
                case AbilityCostKind.Soul:
                    return pEntry.CostValue;
                case AbilityCostKind.Lifespan:
                case AbilityCostKind.Time:
                    return pEntry.CostValue * 0.35f;
                default:
                    return 0f;
            }
        }

        private static void Execute(Actor pCaster, Actor pTarget, Vector2 pCenter, AbilityCodexEntry pEntry)
        {
            float radius = Mathf.Clamp(pEntry.Radius, 1.2f, 7f);
            float damage = DamageOf(pCaster, pEntry);
            string status = SafeStatus(pEntry.StatusId);
            float statusDuration = Mathf.Clamp(pEntry.StatusDuration, 0.5f, 12f);
            if (statusDuration <= 0f) statusDuration = Mathf.Clamp(pEntry.Duration, 1f, 12f);

            switch (pEntry.EffectKind)
            {
                case AbilityEffectKind.Damage:
                    AreaDamage(pCaster, pCenter, radius, damage);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    break;

                case AbilityEffectKind.Dot:
                    // 立即伤害较低，剩余强度交给持续状态（burning/poisoned 自带持续伤害）
                    AreaDamage(pCaster, pCenter, radius, damage * 0.35f);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    break;

                case AbilityEffectKind.Heal:
                    try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, radius, damage * 0.8f); }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] heal " + ex.Message); }
                    if (status == "shield" || status == "rage" || status == "dodge") SelfStatus(pCaster, status, statusDuration);
                    break;

                case AbilityEffectKind.Shield:
                    SelfStatus(pCaster, status ?? "shield", Mathf.Max(2f, pEntry.Duration));
                    break;

                case AbilityEffectKind.Buff:
                    SelfStatus(pCaster, status ?? "rage", Mathf.Max(2f, statusDuration));
                    break;

                case AbilityEffectKind.Debuff:
                    AreaStatus(pCaster, pCenter, radius, status ?? "weakened", statusDuration);
                    AreaDamage(pCaster, pCenter, radius, damage * 0.25f);
                    break;

                case AbilityEffectKind.Control:
                    AreaStatus(pCaster, pCenter, radius, status ?? "stunned", statusDuration);
                    AreaDamage(pCaster, pCenter, radius, damage * 0.2f);
                    break;

                case AbilityEffectKind.Summon:
                    // 真正尝试召唤；没有可召唤目标时退化为落点压制
                    AreaDamage(pCaster, pCenter, radius, damage * 0.6f);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    try
                    {
                        Code.Realm.Prototype.PrototypeDef def = Code.Realm.Prototype.PrototypeRegistry.GetForActor(pCaster);
                        if (def != null && pTarget != null)
                            Code.Realm.Prototype.SummonEngine.TrySummon(pCaster, pTarget, def);
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] summon " + ex.Message); }
                    break;

                case AbilityEffectKind.Move:
                    AreaStatus(pCaster, pCenter, radius, status ?? "slowness", statusDuration);
                    AreaDamage(pCaster, pCenter, radius, damage * 0.2f);
                    break;

                case AbilityEffectKind.Terrain:
                    try
                    {
                        Code.Combat.Fx.CombatFx.ApplyTerrain(pCenter, pEntry.Tier, ElementOf(pEntry.Series), pCaster, 0.6f);
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] terrain " + ex.Message); }
                    AreaDamage(pCaster, pCenter, radius, damage * 0.4f);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    break;

                default: // Utility
                    if (!string.IsNullOrEmpty(status))
                    {
                        if (status == "shield" || status == "rage" || status == "dodge") SelfStatus(pCaster, status, statusDuration);
                        else AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    }
                    try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, radius, damage * 0.4f); }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] utility " + ex.Message); }
                    break;
            }
        }

        private static float DamageOf(Actor pCaster, AbilityCodexEntry pEntry)
        {
            float damage = (70f + pEntry.Tier * 38f) * Mathf.Max(0.2f, pEntry.Power);
            try
            {
                if (pCaster != null && pCaster.stats != null)
                    damage += pCaster.stats["damage"] * 0.9f * Mathf.Max(0.2f, pEntry.Power);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] damage " + ex.Message); }
            return Mathf.Max(1f, damage);
        }

        private static void AreaDamage(Actor pCaster, Vector2 pCenter, float pRadius, float pDamage)
        {
            if (pDamage <= 0f) return;
            try { DSAoEDamageManager.ApplyAreaDamage(pCaster, pCenter, pRadius, pDamage, 0, true, false); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] aoe " + ex.Message); }
        }

        private static void AreaStatus(Actor pCaster, Vector2 pCenter, float pRadius, string pStatus, float pDuration)
        {
            if (string.IsNullOrEmpty(pStatus)) return;
            try { DSAoEDamageManager.ApplyAreaStatus(pCaster, pCenter, pRadius, pStatus, pDuration); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] status " + ex.Message); }
        }

        private static void SelfStatus(Actor pCaster, string pStatus, float pDuration)
        {
            if (pCaster == null || string.IsNullOrEmpty(pStatus)) return;
            try { Code.Core.DSStatusManager.SafeAddStatusEffect(pCaster, pStatus, Mathf.Clamp(pDuration, 0.5f, 30f)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] self status " + ex.Message); }
        }

        /// <summary>只允许已知状态 id，避免图鉴文案里的描述词被当成状态写入。</summary>
        private static string SafeStatus(string pStatusId)
        {
            if (string.IsNullOrEmpty(pStatusId)) return null;
            switch (pStatusId)
            {
                case "burning":
                case "poisoned":
                case "frozen":
                case "stunned":
                case "slowness":
                case "shield":
                case "rage":
                case "dodge":
                case "weakened":
                case "slow":
                    return pStatusId;
                default:
                    return null;
            }
        }

        private static string ElementOf(AbilitySeries pSeries)
        {
            switch (pSeries)
            {
                case AbilitySeries.Element: return "fire";
                case AbilitySeries.Beast: return "wood";
                case AbilitySeries.Body: return "metal";
                case AbilitySeries.Perception: return "spirit";
                case AbilitySeries.Mind: return "spirit";
                case AbilitySeries.Space: return "space";
                case AbilitySeries.Time: return "space";
                case AbilitySeries.Life: return "wood";
                case AbilitySeries.Death: return "blood";
                case AbilitySeries.Fate: return "light";
                case AbilitySeries.Machine: return "machine";
                default: return "spirit";
            }
        }
    }
}
