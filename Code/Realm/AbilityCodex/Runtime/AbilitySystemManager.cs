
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
            _boundWorld = current;
            Fields.Clear();
            AbilityRuntimeState.Reset();
            AbilityCastLifecycle.ClearAll();
            Prototype.TemporaryMorph.ClearAll();
            Prototype.CustomUnitRegistry.ClearAll();
        }

        internal static void AddField(AbilityField pField)
        {
            if (pField == null) return;
            Fields.Add(pField);
        }

        public static void Tick(float pDt)
        {
            EnsureWorldBound();
            if (pDt <= 0f || Fields.Count == 0) return;
            for (int i = Fields.Count - 1; i >= 0; i--)
            {
                AbilityField field = Fields[i];
                if (field == null || field.Ctx == null || field.Ctx.System == null
                    || field.Ctx.Caster == null || !field.Ctx.Caster.isAlive())
                {
                    Fields.RemoveAt(i);
                    continue;
                }
                field.Remaining -= pDt;
                field.SinceTick += pDt;
                if (field.SinceTick >= field.TickEvery)
                {
                    float step = field.SinceTick;
                    field.SinceTick = 0f;
                    PulseyField(field, step);
                }
                if (field.Remaining <= 0f)
                {
                    try { field.Ctx.System.OnExpire(field.Ctx); }
                    catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] expire " + field.Ctx.Entry.Id + " " + ex.Message); }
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
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] sweep " + id + " " + ex.Message); }

            IReadOnlyList<Actor> entered = pField.Entered;
            for (int i = 0; i < entered.Count; i++)
            {
                try { system.OnFieldEnter(pField.Ctx, entered[i]); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] enter " + id + " " + ex.Message); }
            }

            try { system.OnTick(pField.Ctx, pStep); }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] tick " + id + " " + ex.Message); }

            IReadOnlyList<Actor> left = pField.Left;
            for (int i = 0; i < left.Count; i++)
            {
                try { system.OnFieldExit(pField.Ctx, left[i]); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] exit " + id + " " + ex.Message); }
            }

            foreach (KeyValuePair<long, Actor> kv in pField.Inside)
            {
                Actor occupant = kv.Value;
                if (occupant == null || !occupant.isAlive()) continue;
                try { system.OnFieldStay(pField.Ctx, occupant, pStep); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] stay " + id + " " + ex.Message); }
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
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (e == null) { pReason = "条目无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) { pReason = "尚未踏入修行"; return false; }

            // #408 纵深兜底：施法者绑定身份必须与本条目录录一致，未绑定或绑了别的超能一律拒放。
            string boundId = AbilityCodexIdentity.GetId(pCaster);
            if (string.IsNullOrEmpty(boundId) || !string.Equals(boundId, e.Id, System.StringComparison.Ordinal))
            { pReason = "未绑定该图鉴超能"; return false; }

            float hpCost = AbilityKit.HealthCostRatio(e);
            if (hpCost > 0f && pCaster.getHealthRatio() <= hpCost + 0.12f)
            { pReason = "气血不足，无法支付代价"; return false; }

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
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] stage " + e.Id + " " + ex.Message); }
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
                DSDebug.Verbose("[AbilitySystem] technique " + e.Id + " " + ex.Message);
                technique = TechniqueId.None;
                techniqueSkill = null;
            }

            CodexVariantCondition variantContext = VariantContext.FromTechnique(technique);
            CodexVariantPlan variantPlan = VariantResolver.Resolve(e, stage, variantContext);

            var ctx = new AbilityCastContext(pCaster, target, center, e, system, state, stage, technique, techniqueSkill);

            // 每施法者至多一条待施放：蓄力中重复触发不重复扣费、不重复出图
            if (AbilityCastLifecycle.HasPending(pCaster))
            { pReason = "蓄力中"; return false; }

            if (system != null)
            {
                try
                {
                    if (!system.OnPrepare(ctx))
                    { pReason = "施法条件不足"; return false; }
                }
                catch (System.Exception ex)
                {
                    DSDebug.Verbose("[AbilitySystem] prepare " + e.Id + " " + ex.Message);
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
            {
                DSDebug.Verbose("[AbilitySystem] chargeStart " + e.Id + " " + ex.Message);
            }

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

            // 演出先行：按条目 Pattern 铺程序化图元，结算紧跟其后（旧招式演出层已下线，此处是重建的第一层）。
            try { AbilityCodexShow.Play(pCtx); }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] show " + (pEntry != null ? pEntry.Id : "?") + " " + ex.Message); }

            try
            {
                if (pSystem != null) pSystem.OnRelease(pCtx);
            }
            catch (System.Exception ex)
            {
                DSDebug.Verbose("[AbilitySystem] cast " + (pEntry != null ? pEntry.Id : "?") + " " + ex.Message);
            }

            if (pEntry != null && pEntry.EffectKind == AbilityEffectKind.Move)
            {
                try { AbilityShift.ShiftForAbility(caster, pTarget, pCenter, pEntry); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] shift " + pEntry.Id + " " + ex.Message); }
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
            catch (System.Exception) { }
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
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] hit stage " + entry.Id + " " + ex.Message); }

                Vector2 center = FxAnchors.Of(pVictim, pVictim.current_position);
                AbilityRuntimeState state = AbilityRuntimeState.Of(pAttacker, entry.Id);
                var ctx = new AbilityCastContext(pAttacker, pVictim, center, entry, system, state, stage);

                try { system.OnHit(ctx, pVictim); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] hit " + entry.Id + " " + ex.Message); }

                // 像素层：命中瞬间的被动显化（001 出手余火 / 007 短促神光），常驻层不在事件里铺。
                try { Code.Combat.Fx.PxPassiveFx.OnHit(pAttacker, pVictim, entry.Id); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] pxhit " + entry.Id + " " + ex.Message); }
            }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] notifyHit " + ex.Message); }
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
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] struck stage " + entry.Id + " " + ex.Message); }

                Vector2 center = FxAnchors.Of(pVictim, pVictim.current_position);
                AbilityRuntimeState state = AbilityRuntimeState.Of(pVictim, entry.Id);
                var ctx = new AbilityCastContext(pVictim, pAttacker, center, entry, system, state, stage);

                float mult = 1f;
                _struckDepth++;
                try { mult = system.OnStruck(ctx, pAttacker, pIncomingDamage); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] struck " + entry.Id + " " + ex.Message); }
                finally { _struckDepth--; }

                try { Code.Combat.Fx.PxPassiveFx.OnStruck(pVictim, entry.Id); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] pxstruck " + entry.Id + " " + ex.Message); }
                return mult;
            }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] notifyStruck " + ex.Message); return 1f; }
        }
    }
}
