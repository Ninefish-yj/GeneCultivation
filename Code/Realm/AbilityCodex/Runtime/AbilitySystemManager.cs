
using System.Collections.Generic;
using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    public static class AbilitySystemManager
    {
        private static readonly List<AbilityField> Fields = new List<AbilityField>(32);
        private static MapBox _boundWorld;

        /// <summary>当前在场领域场域只读视图（#443 #446）：移动锁判定、视觉遍历共用。</summary>
        internal static IReadOnlyList<AbilityField> FieldsView => Fields;

        private static void EnsureWorldBound()
        {
            MapBox current = World.world;
            if (ReferenceEquals(current, _boundWorld)) return;
            ResetForWorld();
        }

        internal static void ResetForWorld()
        {
            _boundWorld = World.world;
            Fields.Clear();
            AbilityRuntimeState.Reset();
            NineLawSeverRegistry.ClearAll();
            AbilityCastLifecycle.ClearAll();
            Prototype.TemporaryMorph.ClearAll();
            Prototype.CustomUnitRegistry.ClearAll();
            Prototype.UnitFrames.UnitFrameRegistry.ClearAll();
        }

        internal static void AddField(AbilityField pField)
        {
            if (pField == null) return;
            if (IsDomainField(pField))
            {
                // 领域覆盖 / 压制：同施法者重施 → 旧域 Overwritten；与更强者领域重叠（距离 ≤ 半径和 且新主境界更高）→ 旧域 SuppressedByStronger。
                // 同施法者重施时，新领域场像素层已在 PxTechniqueFx.Show → PxDomainFieldFx.BeginCast 替换旧层，这里不再发 Close 以免误收新层。
                Actor caster = pField.Ctx.Caster;
                int newTier = CultivationData.GetRealmTier(caster);
                Vector2 newAnchor = pField.CurrentAnchor();
                for (int i = Fields.Count - 1; i >= 0; i--)
                {
                    AbilityField old = Fields[i];
                    if (old == null || old.Ctx == null || !IsDomainField(old)) continue;
                    bool same = ReferenceEquals(old.Ctx.Caster, caster);
                    bool overlap = Vector2.Distance(old.CurrentAnchor(), newAnchor) <= old.Radius + pField.Radius;
                    int oldTier = CultivationData.GetRealmTier(old.Ctx.Caster);
                    DomainCloseReason reason = DomainSustain.SupersedeReason(same, overlap, newTier, oldTier);
                    if (reason == DomainCloseReason.None) continue;
                    OnDomainFieldRemoved(old, !same);
                    Fields.RemoveAt(i);
                }
                InitDomainSustain(pField);
                Fields.Add(pField);
                if (caster != null) CultivationData.SetDomainActive(caster, true);
                return;
            }
            Fields.Add(pField);
        }

        /// <summary>领域维持状态初始化（施放瞬间）：按施法者境界 / 技巧门槛 / 超能品质 / 当前灵力比例算一份不固定的维持预算。</summary>
        private static void InitDomainSustain(AbilityField pField)
        {
            Actor caster = pField.Ctx.Caster;
            string techId = pField.Ctx.Entry != null ? pField.Ctx.Entry.Id : null;
            AbilityDomainSpec spec = AbilityDomainRegistry.ByTechniqueId(techId);
            int gate = spec != null ? spec.Gate : 6;
            int realm = caster != null ? CultivationData.GetRealmTier(caster) : 6;
            int quality = ResolveQualityGradeIndex(caster);
            float energy = caster != null ? CultivationData.GetEnergy(caster) : 0f;
            float ratio = DomainSustain.EnergyRatio(energy, realm);
            pField.DomainSustainLeft = DomainSustain.InitialBudgetSeconds(realm, gate, quality, ratio);
            pField.DomainNoEnemySeconds = 0f;
            pField.DomainEnemyClock = 0f;
            pField.DomainHasNearbyEnemy = true;   // 首次采样前按「在战斗中」保守处理，避免刚施放即触发脱战宽限
            pField.DomainInitialized = true;
        }

        /// <summary>
        /// 施法者品质档位（1~11）：主超能用持久化品质，普通超能用条目自带品质；
        /// 与单位面板 / 天赋上限同一口径（AbilityQuality.GradeOf(entry, stored)），无身份时按 F 档位 1。
        /// </summary>
        private static int ResolveQualityGradeIndex(Actor caster)
        {
            if (caster == null) return 1;
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(caster);
            if (entry == null) return 1;
            string stored = AbilityCodexIdentity.GetQuality(caster);
            string grade = RealmTalentLimit.ResolveQualityGrade(entry, stored);
            int index = AbilityQuality.GradeIndexOf(grade);
            return index > 0 ? index : 1;
        }

        /// <summary>
        /// 领域运行时收域的每拍推进（DomainSustain 集中口径）：采样敌人（0.25s 节拍）→ 扣灵力 → 扣维持预算 → 汇总条件判定。
        /// 返回 None 表示继续存续；返回非 None 表示应立刻收域。
        /// </summary>
        private static DomainCloseReason StepDomainSustain(AbilityField pField, float pDt)
        {
            Actor caster = pField.Ctx.Caster;
            if (!pField.DomainInitialized) InitDomainSustain(pField);
            pField.DomainEnemyClock -= pDt;
            if (pField.DomainEnemyClock <= 0f)
            {
                Actor enemy = Code.Combat.AI.CombatTargeting.EngagementTarget(caster);
                pField.DomainHasNearbyEnemy = enemy != null &&
                    Vector2.Distance(caster.current_position, enemy.current_position) <= DomainSustain.CombatLeashDistance;
                pField.DomainEnemyClock = 0.25f;
            }
            bool inCombat = pField.DomainHasNearbyEnemy;
            pField.DomainNoEnemySeconds = inCombat ? 0f : pField.DomainNoEnemySeconds + pDt;

            float energy = CultivationData.GetEnergy(caster);
            bool energyEmpty = energy <= 0f;
            if (!energyEmpty)
                CultivationData.SetEnergy(caster, Mathf.Max(0f, energy - DomainSustain.EnergyDrainPerSecond * pDt));
            pField.DomainSustainLeft = DomainSustain.AdvanceSustain(pField.DomainSustainLeft, pDt, inCombat, energyEmpty);

            Vector2 casterFoot = FxAnchors.Of(caster, caster.current_position);
            bool touching = Vector2.Distance(casterFoot, pField.CurrentAnchor()) <= pField.Radius + DomainSustain.FieldLeashExtra;
            bool incapacitated = caster.hasStatus("stunned") || caster.hasStatus("frozen");
            return DomainSustain.Evaluate(caster.isAlive(), incapacitated, touching, inCombat,
                pField.DomainNoEnemySeconds, pField.DomainSustainLeft, false, false, false, false);
        }

        /// <summary>驱散：立即收掉该施法者全部领域场（走正常收域动画与 ds_domain 同步），返回摘掉条数。</summary>
        internal static int DispelDomains(Actor pCaster)
        {
            return RemoveFieldsOf(pCaster);
        }

        /// <summary>该场域是否属于全 290 超能领域（注册表合成领域 dm_sprite_XXX）。</summary>
        private static bool IsDomainField(AbilityField pField)
        {
            return pField != null && pField.Ctx != null && pField.Ctx.Entry != null
                && TechniqueDomainRule.IsDomainTechniqueId(pField.Ctx.Entry.Id);
        }

        /// <summary>该施法者当前是否有任意领域场在场（ds_domain 同步口径）。</summary>
        internal static bool HasAnyDomainField(Actor pCaster)
        {
            if (pCaster == null) return false;
            for (int i = 0; i < Fields.Count; i++)
            {
                AbilityField field = Fields[i];
                if (field != null && field.Ctx != null && ReferenceEquals(field.Ctx.Caster, pCaster) && IsDomainField(field))
                    return true;
            }
            return false;
        }

        /// <summary>域场结束/摘除：通知像素常驻层收域（演完收域散尽再摘），并在该施法者已无领域场在场时把 ds_domain 归零。pCloseFx=false 用于同施法者重施（新层已替换旧层）。</summary>
        private static void OnDomainFieldRemoved(AbilityField pField, bool pCloseFx = true)
        {
            if (!IsDomainField(pField)) return;
            Actor caster = pField.Ctx.Caster;
            string id = pField.Ctx.Entry.Id;
            if (pCloseFx)
            {
                try { PxDomainFieldFx.Close(caster, id); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }
            if (caster != null && !HasAnyDomainField(caster)) CultivationData.SetDomainActive(caster, false);
        }

        /// <summary>该施法者当前是否有指定技巧的在场场域（AI 防叠开同域 / 玩家重复施放判断用）。</summary>
        internal static bool HasFieldOf(Actor pCaster, string pEntryId)
        {
            if (pCaster == null) return false;
            for (int i = 0; i < Fields.Count; i++)
            {
                AbilityField field = Fields[i];
                if (field == null || field.Ctx == null || !ReferenceEquals(field.Ctx.Caster, pCaster)) continue;
                if (field.Ctx.Entry != null && field.Ctx.Entry.Id == pEntryId) return true;
            }
            return false;
        }

        /// <summary>
        /// 收域 / 驱散：把该施法者的在场场域摘出列表（pEntryId 为空 = 该施法者全部场域），返回摘掉的条数。
        /// 主动收域（死亡 / 驱散 / 失能）不走 OnExpire、不再补一跳结算，只摘在场登记；领域场同时通知像素层播收域动画并同步 ds_domain。
        /// </summary>
        internal static int RemoveFieldsOf(Actor pCaster, string pEntryId = null)
        {
            if (pCaster == null) return 0;
            int removed = 0;
            bool anyDomain = false;
            for (int i = Fields.Count - 1; i >= 0; i--)
            {
                AbilityField field = Fields[i];
                if (field == null || field.Ctx == null || !ReferenceEquals(field.Ctx.Caster, pCaster)) continue;
                if (!string.IsNullOrEmpty(pEntryId)
                    && (field.Ctx.Entry == null || field.Ctx.Entry.Id != pEntryId)) continue;
                Fields.RemoveAt(i);
                removed++;
                if (IsDomainField(field))
                {
                    string id = field.Ctx.Entry.Id;
                    try { PxDomainFieldFx.Close(pCaster, id); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
                    anyDomain = true;
                }
            }
            if (anyDomain && !HasAnyDomainField(pCaster)) CultivationData.SetDomainActive(pCaster, false);
            return removed;
        }

        public static void Tick(float pDt)
        {
            EnsureWorldBound();
            if (pDt <= 0f) return;
            // 领域技是战斗释放招式（见 TechniqueCaster / TechniqueDomainCast）：这里只推进在场场域的存续与到期，
            // 不再自动扫描开域；ds_domain 由 AddField / 到期或摘除时的 OnDomainFieldRemoved 同步。
            if (Fields.Count == 0) return;
            for (int i = Fields.Count - 1; i >= 0; i--)
            {
                AbilityField field = Fields[i];
                if (field == null || field.Ctx == null || field.Ctx.System == null
                    || field.Ctx.Caster == null || !field.Ctx.Caster.isAlive())
                {
                    OnDomainFieldRemoved(field);
                    Fields.RemoveAt(i);
                    continue;
                }
                if (IsDomainField(field))
                {
                    // 领域存续不由固定名义时长/招式 Duration 截断：按 DomainSustain 的运行时条件收域（预算/灵力、离场、脱战、失能、被压制等）。
                    DomainCloseReason reason = StepDomainSustain(field, pDt);
                    if (DomainSustain.ShouldClose(reason))
                    {
                        OnDomainFieldRemoved(field);
                        Fields.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    field.Remaining -= pDt;
                }
                field.SinceTick += pDt;
                if (field.SinceTick >= field.TickEvery)
                {
                    float step = field.SinceTick;
                    field.SinceTick = 0f;
                    PulseyField(field, step);
                }
                if (!IsDomainField(field) && field.Remaining <= 0f)
                {
                    try { field.Ctx.System.OnExpire(field.Ctx); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
                    Fields.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 场域的一个节拍：先刷占用得出进出名单，再走进入/驻留/离开三件事，最后才是场内共用的节拍钩子。
        /// 顺序固定——先知道谁进来了，才谈得上对进来的人做什么。
        /// </summary>
        private static void PulseyField(AbilityField pField, float pStep)
        {
            AbilitySystem system = pField.Ctx.System;
            string id = pField.Ctx.Entry != null ? pField.Ctx.Entry.Id : "?";

            try
            {
                WorldTile tile = World.world != null ? World.world.GetTileSimple(
                    (int)pField.CurrentAnchor().x, (int)pField.CurrentAnchor().y) : null;
                if (tile != null)
                    pField.Sweep(Code.Core.WorldQuery.SnapshotNearby(tile, 16, pField.Radius + 2f, false));
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }

            IReadOnlyList<Actor> entered = pField.Entered;
            for (int i = 0; i < entered.Count; i++)
            {
                try { system.OnFieldEnter(pField.Ctx, entered[i]); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }

            // 九律断供闸：失律斩断期内既有场域也停驻留结算（不造成被动伤害 / 状态 / 铺场）；
            // 场域剩余时长照常走，不被挂起延长；斩断结束后恢复节拍。非九律条目不受影响。
            if (!NineLawSeverRegistry.TickSuppressed(pField.Ctx.Caster, id))
            {
                try { system.OnTick(pField.Ctx, pStep); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }

            IReadOnlyList<Actor> left = pField.Left;
            for (int i = 0; i < left.Count; i++)
            {
                try { system.OnFieldExit(pField.Ctx, left[i]); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }

            foreach (KeyValuePair<long, Actor> kv in pField.Inside)
            {
                Actor occupant = kv.Value;
                if (occupant == null || !occupant.isAlive()) continue;
                try { system.OnFieldStay(pField.Ctx, occupant, pStep); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }
        }

        /// <summary>
        /// 主动施放出口（预留）：直接吃目录条目，不做招式壳包装。
        /// 超能是修炼途径，不由此出口触发；本方法留给招式/技巧层接入后复用结算与演出顺序。
        /// </summary>
        public static bool Cast(Actor pCaster, AbilityCodexEntry e, Actor pPreferredTarget, out string pReason)
        {
            EnsureWorldBound();
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = Code.UI.UILocalization.Tr("单位无效", "Invalid unit"); return false; }
            if (e == null) { pReason = Code.UI.UILocalization.Tr("条目无效", "Invalid entry"); return false; }
            if (World.world == null || World.world.isPaused()) { pReason = Code.UI.UILocalization.Tr("世界暂停", "World paused"); return false; }

            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) { pReason = Code.UI.UILocalization.Tr("尚未踏入修行", "Unit has not begun cultivation"); return false; }

            // #408 纵深兜底：施法者绑定身份必须与本条目录录一致，未绑定或绑了别的超能一律拒放。
            string boundId = AbilityCodexIdentity.GetId(pCaster);
            if (string.IsNullOrEmpty(boundId) || !string.Equals(boundId, e.Id, System.StringComparison.Ordinal))
            { pReason = Code.UI.UILocalization.Tr("未绑定该图鉴超能", "This codex ability is not bound"); return false; }

            float hpCost = AbilityKit.HealthCostRatio(e);
            if (hpCost > 0f && pCaster.getHealthRatio() <= hpCost + 0.12f)
            { pReason = Code.UI.UILocalization.Tr("气血不足，无法支付代价", "Not enough HP to pay the cost"); return false; }

            Actor target = pPreferredTarget;
            if (target == null || target == pCaster || !target.isAlive())
                target = pCaster.attack_target as Actor;
            if (target == null || target == pCaster || !target.isAlive()) target = null;

            // Utility 此前被无条件判为"以自身为中心"。但 55 条 Utility 里大量是标记、
            // 投掷、位移类，落点应该在目标身上；一律按自身算会让"贴到敌人身上"的
            // 特效铺在自己脚下。按 Pattern 拆：Buff/Field 才是自身铺场，其余打目标。
            // 判定口径集中在 AbilityAnchor，Field 锚点模式复用同一规则（#443）。
            bool selfCentered = AbilityAnchor.IsSelfCentered(e);

            Vector2 center = selfCentered
                ? FxAnchors.Of(pCaster, pCaster.current_position)
                : target != null
                    ? FxAnchors.Of(target, target.current_position) + new Vector2(0f, 0.35f)
                    : FxAnchors.Of(pCaster, pCaster.current_position) + new Vector2(1f, 0.2f);

            int stage = 1;
            try { stage = AbilityCodexStages.StageOf(pCaster); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            AbilitySystem system = AbilitySystemRegistry.Resolve(e.Id);
            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, e.Id);

            TechniqueId technique = TechniqueId.None;
            CodexSkill techniqueSkill = null;
            try
            {
                technique = TechniqueId.None;
                techniqueSkill = null;
            }
            catch (System.Exception ex)
            {
                Code.Core.Safe.Report("AbilitySystem", ex);
                technique = TechniqueId.None;
                techniqueSkill = null;
            }

            CodexVariantCondition variantContext = VariantContext.FromTechnique(technique);
            CodexVariantPlan variantPlan = VariantResolver.Resolve(e, stage, variantContext);

            var ctx = new AbilityCastContext(pCaster, target, center, e, system, state, stage, technique, techniqueSkill);

            // 每施法者至多一条待施放：蓄力中重复触发不重复扣费、不重复出图
            if (AbilityCastLifecycle.HasPending(pCaster))
            { pReason = Code.UI.UILocalization.Tr("蓄力中", "Charging"); return false; }

            if (system != null)
            {
                bool prepareResult;
                System.Exception prepareError = null;
                try
                {
                    prepareResult = system.OnPrepare(ctx);
                }
                catch (System.Exception ex)
                {
                    prepareError = ex;
                    prepareResult = false;
                }

                AbilityPrepareGate.Verdict verdict = AbilityPrepareGate.Evaluate(prepareResult, prepareError);
                if (verdict.Reject)
                {
                    // 否决施法：上报异常（不静默吞掉），给出玩家可见失败原因；不扣费、不进入释放 / 蓄力流程。
                    if (prepareError != null) Code.Core.Safe.Report("AbilitySystem", prepareError);
                    pReason = verdict.Reason == PrepareRejectReason.PrepareFailed
                        ? Code.UI.UILocalization.Tr("施法准备失败", "Failed to prepare ability")
                        : Code.UI.UILocalization.Tr("施法条件不足", "Cast conditions not met");
                    return false;
                }
            }

            AbilityCostEngine.Pay(pCaster, e);

            bool highSpeed = AnnualTickManager.IsHighSpeed;

            if (!AbilityCastLifecycle.ShouldCharge(e, tier, highSpeed))
            {
                ReleaseCast(ctx, system, state, e, target, center, stage, techniqueSkill, variantPlan, tier);
                return true;
            }

            // 蓄力路径：起手钩子 + 蓄力光球演出 + 登记待施放 + Wind cue 延迟释放
            try
            {
                if (system != null) system.OnChargeStart(ctx);
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilitySystem", ex); }

            var pending = new AbilityCastLifecycle.PendingCast(ctx, variantPlan, selfCentered);
            AbilityCastLifecycle.Register(pending);

            MoveScript.Play(pCaster, tier, new MoveCue(
                AbilityCastLifecycle.ChargeSeconds(e, tier),
                MoveTempo.Wind,
                () => AbilityCastLifecycle.FireRelease(pCaster)));
            return true;
        }

        /// <summary>释放结算统一出口：特效演出 → OnRelease → Move 条目位移 → state 记账。
        /// 同步路径与蓄力延迟路径共用，保持现行顺序。</summary>
        private static void ReleaseCast(AbilityCastContext pCtx, AbilitySystem pSystem,
            AbilityRuntimeState pState, AbilityCodexEntry pEntry, Actor pTarget, Vector2 pCenter,
            int pStage, CodexSkill pTechniqueSkill, CodexVariantPlan pPlan, int pTier)
        {
            Actor caster = pCtx != null ? pCtx.Caster : null;

            // 超能自身不单独出施放特效：只走结算（OnRelease / Move / state），演出由领域场与 529 条技巧像素特效承担。
            try
            {
                if (pSystem != null) pSystem.OnRelease(pCtx);
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilitySystem", ex); }

            if (pEntry != null && pEntry.EffectKind == AbilityEffectKind.Move)
            {
                try { AbilityShift.ShiftForAbility(caster, pTarget, pCenter, pEntry); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }

            if (pState != null)
            {
                pState.CastCount++;
                pState.LastCastAt = Time.realtimeSinceStartup;
            }
        }

        /// <summary>蓄力 cue 回调桥接：登记册校验通过后交回释放结算。</summary>
        internal static void CompleteRelease(AbilityCastLifecycle.PendingCast pPending)
        {
            if (pPending == null || pPending.Ctx == null) return;
            AbilityCastContext ctx = pPending.Ctx;
            int relTier = 0;
            try { relTier = CultivationData.GetRealmTier(ctx.Caster); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilitySystem", __safeEx); }
            ReleaseCast(ctx, pPending.System, pPending.State, pPending.Entry, pPending.Target,
                ctx.Center, ctx.Stage, ctx.TechniqueSkill, pPending.VariantPlan, relTier);
        }

        /// <summary>外部取消待施放蓄力（中断接线入口）。</summary>
        public static void CancelCharge(Actor pCaster)
        {
            AbilityCastLifecycle.CancelCharge(pCaster);
        }

        public static void NotifyHit(Actor pAttacker, Actor pVictim)
        {
            if (pAttacker == null || pVictim == null || !pAttacker.isAlive()) return;
            try
            {
                AbilityCodexEntry entry = AbilityCodexIdentity.Get(pAttacker);
                if (entry == null) return;
                AbilitySystem system = AbilitySystemRegistry.Resolve(entry.Id);
                if (system == null) return;

                int stage = 1;
                try { stage = AbilityCodexStages.StageOf(pAttacker); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }

                Vector2 center = FxAnchors.Of(pVictim, pVictim.current_position);
                AbilityRuntimeState state = AbilityRuntimeState.Of(pAttacker, entry.Id);
                var ctx = new AbilityCastContext(pAttacker, pVictim, center, entry, system, state, stage);

                try { system.OnHit(ctx, pVictim); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }

                // 像素层：命中瞬间的被动显化（001 出手余火 / 007 短促神光），常驻层不在事件里铺。
                try { Code.Combat.Fx.PxPassiveFx.OnHit(pAttacker, pVictim, entry.Id); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
        }

        // 受击反应递归深度：反弹/反击会再次触发 getHit，深度>1 时不再连锁反应，避免乒乓死循环
        private static int _struckDepth;

        public static float NotifyStruck(Actor pVictim, Actor pAttacker, float pIncomingDamage)
        {
            if (_struckDepth > 0) return 1f;
            if (pVictim == null || pAttacker == null || !pVictim.isAlive()) return 1f;
            try
            {
                AbilityCodexEntry entry = AbilityCodexIdentity.Get(pVictim);
                if (entry == null) return 1f;
                AbilitySystem system = AbilitySystemRegistry.Resolve(entry.Id);
                if (system == null) return 1f;

                int stage = 1;
                try { stage = AbilityCodexStages.StageOf(pVictim); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }

                Vector2 center = FxAnchors.Of(pVictim, pVictim.current_position);
                AbilityRuntimeState state = AbilityRuntimeState.Of(pVictim, entry.Id);
                var ctx = new AbilityCastContext(pVictim, pAttacker, center, entry, system, state, stage);

                float mult = 1f;
                _struckDepth++;
                try { mult = system.OnStruck(ctx, pAttacker, pIncomingDamage); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
                finally { _struckDepth--; }

                try { Code.Combat.Fx.PxPassiveFx.OnStruck(pVictim, entry.Id); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); }
                return mult;
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilitySystem", ex); return 1f; }
        }
    }
}
