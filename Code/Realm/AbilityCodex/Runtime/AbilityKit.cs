
using Code.Combat;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilityKit
    {
        internal static float HealthCostRatio(AbilityCodexEntry pEntry)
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

        internal static void ExecuteDefault(AbilityCastContext pCtx)
        {
            Actor pCaster = pCtx.Caster;
            Actor pTarget = pCtx.Target;
            Vector2 pCenter = pCtx.Center;
            AbilityCodexEntry pEntry = pCtx.Entry;

            float radius = Mathf.Clamp(pEntry.Radius, 1.2f, 7f);
            float damage = DamageOf(pCaster, pEntry);
            string status = RootedStatusResolver.Derive(pEntry, SafeStatus(pEntry.StatusId));
            float statusDuration = Mathf.Clamp(pEntry.StatusDuration, 0.5f, 12f);
            if (statusDuration <= 0f) statusDuration = Mathf.Clamp(pEntry.Duration, 1f, 12f);

            switch (pEntry.EffectKind)
            {
                case AbilityEffectKind.Damage:
                    AreaDamage(pCaster, pCenter, radius, damage);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    break;

                case AbilityEffectKind.Dot:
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
                    AreaDamage(pCaster, pCenter, radius, damage * 0.6f);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    try
                    {
                        if (pTarget != null)
                            Code.Realm.Prototype.SummonEngine.TrySummon(pCaster, pTarget, pEntry);
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] summon " + ex.Message); }
                    break;

                case AbilityEffectKind.Move:
                {
                    bool shifted = false;
                    try { shifted = AbilityShift.ShiftForAbility(pCaster, pTarget, pCenter, pEntry); }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] shift " + ex.Message); }
                    Vector2 moveCenter = shifted && pCaster != null ? pCaster.current_position : pCenter;
                    AreaStatus(pCaster, moveCenter, radius, status ?? "slowness", statusDuration);
                    AreaDamage(pCaster, moveCenter, radius, damage * 0.2f);
                    break;
                }

                case AbilityEffectKind.Terrain:
                    try
                    {
                        int realmTier = Code.Data.CultivationData.GetRealmTier(pCaster);
                        Code.Combat.Fx.CombatFx.ApplyTerrain(pCenter, realmTier > 0 ? realmTier : 1,
                            ElementOf(pEntry.Series), pCaster, 0.6f);
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] terrain " + ex.Message); }
                    AreaDamage(pCaster, pCenter, radius, damage * 0.4f);
                    AreaStatus(pCaster, pCenter, radius, status, statusDuration);
                    break;

                default:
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

        /// <summary>
        /// 领域当前锚点（#443 #448）：跟随类（自身中心铺场）取施法者实时位置；定点类锁定释放快照 Center。
        /// 供条目 OnTick 驻留节拍替换旧的固定 Center 快照。
        /// </summary>
        internal static Vector2 AnchorOf(AbilityCastContext pCtx)
        {
            if (pCtx == null) return Vector2.zero;
            if (AbilityAnchor.IsSelfCentered(pCtx.Entry)
                && pCtx.Caster != null && pCtx.Caster.isAlive())
                return pCtx.Caster.current_position;
            return pCtx.Center;
        }

        internal static float DamageOf(Actor pCaster, AbilityCodexEntry pEntry)
        {
            float damage = (72f + pEntry.Tier * 34f) * Mathf.Max(0.2f, pEntry.Power);
            try
            {
                if (pCaster != null && pCaster.stats != null)
                    damage += pCaster.stats["damage"] * 0.9f * Mathf.Max(0.2f, pEntry.Power);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] damage " + ex.Message); }
            return Mathf.Max(1f, damage);
        }

        internal static void AreaDamage(Actor pCaster, Vector2 pCenter, float pRadius, float pDamage)
        {
            if (pDamage <= 0f) return;
            try { DSAoEDamageManager.ApplyAreaDamage(pCaster, pCenter, pRadius, pDamage, 0, true, false); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] aoe " + ex.Message); }
        }

        internal static void AreaStatus(Actor pCaster, Vector2 pCenter, float pRadius, string pStatus, float pDuration)
        {
            if (string.IsNullOrEmpty(pStatus)) return;
            try { DSAoEDamageManager.ApplyAreaStatus(pCaster, pCenter, pRadius, pStatus, pDuration); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] status " + ex.Message); }
        }

        internal static void AreaHeal(Actor pCaster, Vector2 pCenter, float pRadius, float pAmount)
        {
            if (pAmount <= 0f) return;
            try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, pRadius, pAmount); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] heal " + ex.Message); }
        }

        internal static void SelfHeal(Actor pActor, float pAmount)
        {
            if (pActor == null || pAmount <= 0f || !pActor.isAlive()) return;
            if (float.IsNaN(pAmount) || float.IsInfinity(pAmount)) return;
            pActor.changeHealth(Mathf.RoundToInt(pAmount));
        }

        /// <summary>
        /// 铺一个持续场域。pDomainVisual 传 null 时按"本次施放是否处于领域状态"判定：
        /// 技巧层/条目形态为 <see cref="AbilityFxPattern.Field"/> 即视为领域展开，挂领域视觉与移动锁；
        /// 显式传 true/false 仍以调用方为准。
        /// </summary>
        internal static AbilityField SpawnField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery, bool? pDomainVisual = null)
        {
            if (pCtx == null) return null;
            bool domain = pDomainVisual ?? IsDomainCast(pCtx);
            AbilityField field = new AbilityField(pCtx, pRadius, pDuration, pTickEvery, domain);
            AbilitySystemManager.AddField(field);
            return field;
        }

        private static bool IsDomainCast(AbilityCastContext pCtx)
        {
            try
            {
                CodexSkill skill = pCtx.TechniqueSkill;
                AbilityFxPattern pattern = skill != null
                    ? skill.Pattern
                    : (pCtx.Entry != null ? pCtx.Entry.Pattern : AbilityFxPattern.Burst);
                return pattern == AbilityFxPattern.Field;
            }
            catch (System.Exception) { return false; }
        }

        internal static void Mark(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.State == null || pVictim == null) return;
            pCtx.State.Mark(pVictim.getID());
        }

        internal static bool ConsumeMark(AbilityCastContext pCtx, Actor pVictim)
        {
            return pCtx != null && pCtx.State != null && pVictim != null && pCtx.State.ConsumeMark(pVictim.getID());
        }

        internal static void SelfStatus(Actor pCaster, string pStatus, float pDuration)
        {
            if (pCaster == null || string.IsNullOrEmpty(pStatus)) return;
            try { Code.Core.DSStatusManager.SafeAddStatusEffect(pCaster, pStatus, Mathf.Clamp(pDuration, 0.5f, 30f)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] self status " + ex.Message); }
        }

        /// <summary>把半径内敌人沿径向推开；强度单位为世界格。</summary>
        internal static int Knockback(Actor pCaster, Vector2 pCenter, float pRadius, float pStrength)
        {
            if (pCaster == null || pStrength <= 0f) return 0;
            try { return AbilityShift.Knockback(pCaster, pCenter, Mathf.Clamp(pRadius, 1f, 8f), pStrength); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityKit] knockback " + ex.Message); return 0; }
        }

        /// <summary>
        /// 改写地形。396 条里有 7 条 EffectKind 是 Terrain，但此前没有一条调用
        /// ApplyTerrain，地形语义完全丢失，只剩一圈范围伤害。
        /// </summary>
        internal static void Terrain(Actor pCaster, Vector2 pCenter, string pElement, float pScale = 0.8f)
        {
            if (pCaster == null || World.world == null) return;
            try
            {
                Code.Combat.Fx.CombatFx.ApplyTerrain(pCenter, Code.Data.CultivationData.GetRealmTier(pCaster),
                    pElement, pCaster, pScale);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityKit] terrain " + ex.Message); }
        }

        internal static string SafeStatus(string pStatusId)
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
                case "ds_rooted":
                    return pStatusId;
                default:
                    return null;
            }
        }

        internal static string ElementOf(AbilitySeries pSeries)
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
