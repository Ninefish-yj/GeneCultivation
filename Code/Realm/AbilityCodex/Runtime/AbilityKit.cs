
using Code.Combat;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilityKit
    {
        /// <summary>Utility 型（自身净化）要解掉的减益：只用既有状态白名单里的三个。</summary>
        private static readonly string[] CleanseList = { "weakened", "slowness", "slow" };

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
            if (pEntry == null) return;

            int tier = pCaster != null ? AbilityCodexIdentity.GetTier(pCaster) : 0;
            AbilityResolutionPlan plan = AbilityResolutionPlan.BuildAtTier(pEntry, tier, CasterDamageBonus(pCaster));
            if (plan == null) return;
            float radius = plan.Radius;

            switch (plan.Kind)
            {
                case AbilityEffectKind.Damage:
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId, plan.StatusDuration);
                    break;

                case AbilityEffectKind.Dot:
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId, plan.StatusDuration);
                    break;

                case AbilityEffectKind.Heal:
                    try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, radius, plan.Heal); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    if (plan.StatusIsSelf) SelfStatus(pCaster, plan.StatusId, plan.StatusDuration);
                    break;

                case AbilityEffectKind.Shield:
                    SelfStatus(pCaster, plan.StatusId ?? "shield", plan.StatusDuration);
                    break;

                case AbilityEffectKind.Buff:
                    SelfStatus(pCaster, plan.StatusId ?? "rage", plan.StatusDuration);
                    break;

                case AbilityEffectKind.Debuff:
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId ?? "weakened", plan.StatusDuration);
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    break;

                case AbilityEffectKind.Control:
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId ?? "stunned", plan.StatusDuration);
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    break;

                case AbilityEffectKind.Summon:
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId, plan.StatusDuration);
                    try
                    {
                        if (pTarget != null)
                        {
                            // 技巧/条目级映射显式作为 overrideAssetId 传入引擎；表未命中传 null，
                            // 引擎内仍有映射表二次查询与系别随机兜底，缺省回退保留。
                            string overrideAssetId;
                            SummonAssetTable.TryGet(pEntry.Id, out overrideAssetId);
                            Code.Realm.Prototype.SummonEngine.TrySummon(pCaster, pTarget, pEntry, overrideAssetId: overrideAssetId);
                        }
                    }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    break;

                case AbilityEffectKind.Move:
                {
                    bool shifted = false;
                    try { shifted = AbilityShift.ShiftForAbility(pCaster, pTarget, pCenter, pEntry); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    Vector2 moveCenter = shifted && pCaster != null ? pCaster.current_position : pCenter;
                    AreaStatus(pCaster, moveCenter, radius, plan.StatusId ?? "slowness", plan.StatusDuration);
                    AreaDamage(pCaster, moveCenter, radius, plan.Damage);
                    break;
                }

                case AbilityEffectKind.Terrain:
                    try
                    {
                        int realmTier = Code.Data.CultivationData.GetRealmTier(pCaster);
                        Code.Combat.Fx.CombatFx.ApplyTerrainAt(pCenter, plan.TerrainRadius,
                            realmTier > 0 ? realmTier : 1, plan.TerrainElement, pCaster);
                    }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    AreaDamage(pCaster, pCenter, radius, plan.Damage);
                    AreaStatus(pCaster, pCenter, radius, plan.StatusId, plan.StatusDuration);
                    break;

                case AbilityEffectKind.Utility:
                    // 自身净化（平心这类）：先解掉身上的削韧与减速，再补一点自愈。
                    try
                    {
                        if (plan.Cleanse && pCaster != null)
                        {
                            for (int i = 0; i < CleanseList.Length; i++)
                                if (pCaster.hasStatus(CleanseList[i]))
                                    Code.Core.DSStatusManager.RemoveStatus(pCaster, CleanseList[i]);
                        }
                    }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, radius, plan.Heal); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
                    break;

                default:
                    if (!string.IsNullOrEmpty(plan.StatusId))
                    {
                        if (plan.StatusIsSelf) SelfStatus(pCaster, plan.StatusId, plan.StatusDuration);
                        else AreaStatus(pCaster, pCenter, radius, plan.StatusId, plan.StatusDuration);
                    }
                    try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, radius, plan.Heal); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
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
            int tier = pCaster != null ? AbilityCodexIdentity.GetTier(pCaster) : 0;
            return AbilityResolutionPlan.DamageOfAtTier(pEntry, tier, CasterDamageBonus(pCaster));
        }

        internal static float CasterDamageBonus(Actor pCaster)
        {
            try
            {
                if (pCaster != null && pCaster.stats != null)
                    return pCaster.stats["damage"];
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
            return 0f;
        }

        internal static void AreaDamage(Actor pCaster, Vector2 pCenter, float pRadius, float pDamage, float pMinDecay = 0f)
        {
            if (pDamage <= 0f) return;
            try { DSAoEDamageManager.ApplyAreaDamage(pCaster, pCenter, pRadius, pDamage, 0, true, false, pMinDecay); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        internal static void AreaStatus(Actor pCaster, Vector2 pCenter, float pRadius, string pStatus, float pDuration)
        {
            if (string.IsNullOrEmpty(pStatus)) return;
            try { DSAoEDamageManager.ApplyAreaStatus(pCaster, pCenter, pRadius, pStatus, pDuration); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        internal static void AreaHeal(Actor pCaster, Vector2 pCenter, float pRadius, float pAmount)
        {
            if (pAmount <= 0f) return;
            try { DSAoEDamageManager.ApplyAreaHeal(pCaster, pCenter, pRadius, pAmount); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        internal static void SelfHeal(Actor pActor, float pAmount)
        {
            if (pActor == null || pAmount <= 0f || !pActor.isAlive()) return;
            if (float.IsNaN(pAmount) || float.IsInfinity(pAmount)) return;
            pActor.changeHealth(Mathf.RoundToInt(pAmount));
        }

        /// <summary>
        /// 九律反噬自伤（火·反卷 / 水·倒灌）：失律斩断后把反卷一记记到承用者本人。
        /// 走既有代价 / 状态管线：气血直扣（留 1 点不自杀），状态取条目自身；仅 <see cref="NineLawBacklashRules.IsEligible"/> 名册内条目生效。
        /// 边界：施法者为空 / 已死 / 条目不在反噬名册时直接返回；不铺场、不波及敌方范围。
        /// </summary>
        internal static void ApplyBacklash(Actor pCaster, AbilityCodexEntry pEntry)
        {
            if (pCaster == null || pEntry == null || !pCaster.isAlive()) return;
            if (!NineLawBacklashRules.IsEligible(pEntry.Id)) return;
            try
            {
                float baseDamage = DamageOf(pCaster, pEntry);
                NineLawBacklashRules.Plan plan = NineLawBacklashRules.PlanBacklash(baseDamage, pEntry.StatusId, pEntry.StatusDuration);
                if (plan.HasDamage)
                {
                    int health = Mathf.RoundToInt(pCaster.getHealth());
                    int loss = Mathf.Clamp(Mathf.RoundToInt(plan.Damage), 0, Mathf.Max(0, health - 1));
                    if (loss > 0) pCaster.changeHealth(-loss);
                }
                if (plan.HasStatus) SelfStatus(pCaster, plan.StatusId, plan.StatusDuration);
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        /// <summary>
        /// 铺一个持续场域（六阶开域：`TechniqueCaster` 判定 isField 后由六阶域技调用，留场结算走 `TechniqueFieldSystem`）。
        /// 半径/时长完全按调用方传入值使用。
        /// </summary>
        internal static AbilityField SpawnField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery)
        {
            if (pCtx == null) return null;
            AbilityField field = new AbilityField(pCtx, pRadius, pDuration, pTickEvery);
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

        /// <summary>余温窗口内才成立；窗口外的旧标记作废。</summary>
        internal static bool ConsumeMarkWithin(AbilityCastContext pCtx, Actor pVictim, float pWindow)
        {
            return pCtx != null && pCtx.State != null && pVictim != null
                && pCtx.State.ConsumeMarkWithin(pVictim.getID(), pWindow);
        }

        internal static void SelfStatus(Actor pCaster, string pStatus, float pDuration)
        {
            if (pCaster == null || string.IsNullOrEmpty(pStatus)) return;
            try { Code.Core.DSStatusManager.SafeAddStatusEffect(pCaster, pStatus, Mathf.Clamp(pDuration, 0.5f, 30f)); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        /// <summary>把半径内敌人沿径向推开；强度单位为世界格。</summary>
        internal static int Knockback(Actor pCaster, Vector2 pCenter, float pRadius, float pStrength)
        {
            if (pCaster == null || pStrength <= 0f) return 0;
            try { return AbilityShift.Knockback(pCaster, pCenter, Mathf.Clamp(pRadius, 1f, 8f), pStrength); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); return 0; }
        }

        /// <summary>
        /// 改写地形（直接半径口径）：按技巧自身 Radius 破坏地面，元素按所属超能系列解析（火系 → FireLava）。
        /// </summary>
        internal static void Terrain(Actor pCaster, Vector2 pCenter, string pElement, float pRadius)
        {
            if (pCaster == null || World.world == null) return;
            try
            {
                int realmTier = Code.Data.CultivationData.GetRealmTier(pCaster);
                Code.Combat.Fx.CombatFx.ApplyTerrainAt(pCenter, pRadius, realmTier > 0 ? realmTier : 1,
                    pElement, pCaster);
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityKit", ex); }
        }

        internal static string SafeStatus(string pStatusId)
        {
            return AbilityResolutionPlan.SafeStatus(pStatusId);
        }

        internal static string ElementOf(AbilitySeries pSeries)
        {
            return AbilityResolutionPlan.ElementOf(pSeries);
        }
    }
}
