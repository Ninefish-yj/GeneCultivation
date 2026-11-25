// ============================================================
// 文件: AbilityKit.cs
// 职责: 超能通用原语（范围伤害/状态/治疗/召唤/地形）。
//       由旧 AbilityCodexEffect 迁移而来，行为逐行保持一致。
// ============================================================

using Code.Combat;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilityKit
    {
        /// <summary>该条目会真实扣除的最大生命比例（非气血代价返回 0）。</summary>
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

        /// <summary>旧版默认结算：按 EffectKind 分发。</summary>
        internal static void ExecuteDefault(AbilityCastContext pCtx)
        {
            Actor pCaster = pCtx.Caster;
            Actor pTarget = pCtx.Target;
            Vector2 pCenter = pCtx.Center;
            AbilityCodexEntry pEntry = pCtx.Entry;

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
                        if (pTarget != null)
                            Code.Realm.Prototype.SummonEngine.TrySummon(pCaster, pTarget, pEntry);
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityCodex] summon " + ex.Message); }
                    break;

                case AbilityEffectKind.Move:
                {
                    // v0.59.41：位移类此前只有"范围减速+伤害"，坐标一步没动。
                    // 这里兜底搬人（有自定义系统的走 AbilitySystemManager 的统一入口），
                    // 余波以落点为中心——"落点余波"才成立。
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
                        // 地形半径按施法者境界（1~13）算，超能阶位(1~9)只决定效果强度
                        int realmTier = Code.Data.CultivationData.GetRealmTier(pCaster);
                        Code.Combat.Fx.CombatFx.ApplyTerrain(pCenter, realmTier > 0 ? realmTier : 1,
                            ElementOf(pEntry.Series), pCaster, 0.6f);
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

        internal static float DamageOf(Actor pCaster, AbilityCodexEntry pEntry)
        {
            // F~SSS 9 阶：106 → 378，避免 9 阶后基础伤害随档位线性膨胀过高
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

        /// <summary>自身治疗；原版没有 heal(float,bool)，统一走 changeHealth。</summary>
        internal static void SelfHeal(Actor pActor, float pAmount)
        {
            if (pActor == null || pAmount <= 0f || !pActor.isAlive()) return;
            if (float.IsNaN(pAmount) || float.IsInfinity(pAmount)) return;
            pActor.changeHealth(Mathf.RoundToInt(pAmount));
        }

        /// <summary>注册一个持续力场；由主系统按帧推进 tick 与结束。</summary>
        /// <param name="pDomainVisual">是否领域/壁类场域：存活期内挂领域视觉盘面。</param>
        internal static AbilityField SpawnField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery, bool pDomainVisual = false)
        {
            if (pCtx == null) return null;
            AbilityField field = new AbilityField(pCtx, pRadius, pDuration, pTickEvery, pDomainVisual);
            AbilitySystemManager.AddField(field);
            return field;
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

        /// <summary>只允许已知状态 id，避免图鉴文案里的描述词被当成状态写入。</summary>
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
