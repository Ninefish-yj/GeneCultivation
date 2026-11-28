// ============================================================
// 文件: AbilitySystemManager.cs
// 职责: 超能施法主系统——唯一入口，负责校验/代价/目标/段位/调子系。
// 说明: 具体机制全部在 AbilitySystem 实例；本类不承载任何 EffectKind 分支。
// ============================================================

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

        /// <summary>世界切换/读档时清空跨世界残留：持续场与按单位缓存的运行时状态。</summary>
        private static void EnsureWorldBound()
        {
            MapBox current = World.world;
            if (ReferenceEquals(current, _boundWorld)) return;
            _boundWorld = current;
            for (int i = 0; i < Fields.Count; i++) ReleaseFieldVisual(Fields[i]);
            Fields.Clear();
            AbilityRuntimeState.Reset();
            Prototype.TemporaryMorph.ClearAll();
            Prototype.CustomUnitRegistry.ClearAll();
        }

        internal static void AddField(AbilityField pField)
        {
            if (pField == null) return;
            Fields.Add(pField);
            TrackFieldVisual(pField);
        }

        private static void TrackFieldVisual(AbilityField pField)
        {
            if (pField == null || !pField.DomainVisual) return;
            if (pField.Ctx == null) return;
            DSDomainSystem.RegisterFieldVisual(pField.Ctx.Caster);
        }

        private static void ReleaseFieldVisual(AbilityField pField)
        {
            if (pField == null || !pField.DomainVisual) return;
            if (pField.Ctx == null) return;
            DSDomainSystem.ReleaseFieldVisual(pField.Ctx.Caster);
        }

        /// <summary>由战斗帧驱动调用；推进所有持续力场。</summary>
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
                    ReleaseFieldVisual(field);
                    Fields.RemoveAt(i);
                    continue;
                }
                field.Remaining -= pDt;
                field.SinceTick += pDt;
                if (field.SinceTick >= field.TickEvery)
                {
                    float step = field.SinceTick;
                    field.SinceTick = 0f;
                    try { field.Ctx.System.OnTick(field.Ctx, step); }
                    catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] tick " + field.Ctx.Entry.Id + " " + ex.Message); }
                }
                if (field.Remaining <= 0f)
                {
                    try { field.Ctx.System.OnExpire(field.Ctx); }
                    catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] expire " + field.Ctx.Entry.Id + " " + ex.Message); }
                    ReleaseFieldVisual(field);
                    Fields.RemoveAt(i);
                }
            }
        }

        public static bool Cast(Actor pCaster, ProtoSkill pSkill, Actor pPreferredTarget, out string pReason)
        {
            EnsureWorldBound();
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (pSkill == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            AbilityCodexEntry e = AbilityCodexEffect.EntryOf(pSkill);
            if (e == null) { pReason = "图鉴条目缺失"; return false; }

            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) { pReason = "尚未踏入修行"; return false; }

            // 气血代价的自保线：代价再真实，也不让单位把自己一次性抽死
            float hpCost = AbilityKit.HealthCostRatio(e);
            if (hpCost > 0f && pCaster.getHealthRatio() <= hpCost + 0.12f)
            { pReason = "气血不足，无法支付代价"; return false; }

            Actor target = pPreferredTarget;
            if (target == null || target == pCaster || !target.isAlive())
                target = pCaster.attack_target as Actor;
            if (target == null || target == pCaster || !target.isAlive()) target = null;

            // 自身向的能力以自己为圆心（治疗/护盾/增益/功能），其余落在目标或身前
            bool selfCentered = e.EffectKind == AbilityEffectKind.Heal
                || e.EffectKind == AbilityEffectKind.Shield
                || e.EffectKind == AbilityEffectKind.Buff
                || e.EffectKind == AbilityEffectKind.Utility;

            // 攻击落点与实际渲染位置对齐（含招式位移/真实飞行高度），
            // 否则单位突进/腾空时特效会留在原地，出现"攻击与单位分离"。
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
            var ctx = new AbilityCastContext(pCaster, target, center, e, system, state, stage);

            // 子系统可先否决施法；否决时尚未支付代价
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

            // 代价先付：代价不是文案，必须在效果之前落到血量/状态上。
            AbilityCostEngine.Pay(pCaster, e);

            AbilityCodexFx.Play(pCaster, center, e, target, stage);

            // v0.59.10：普攻满怒释放超能时，同步播放该超能所属系列终极招的外部序列帧演出。
            // 不走 CombatMoveDirector.Execute（会与 AbilityKit 的真实结算造成双倍伤害/击停），
            // 只播帧；且放开原 zoom≤60 门禁——仅要求落点在屏，拉远视角也能看到大招演出。
            try
            {
                CombatMove fxMove = CombatMoveRegistry.ClimaxFxFor(e, tier);
                if (fxMove != null && CombatFxCore.OnScreen(center, 0.1f))
                    CombatMoveDirector.PlayUltimateExternalFrame(fxMove, center, tier);
            }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] cast fx " + e.Id + " " + ex.Message); }

            try
            {
                // 唯一结算入口：子系统基类默认 OnCast 承担通用 EffectKind 结算，
                // 独特条目由 Registry 内的覆写工厂提供新机制；不再保留独立旧旁路。
                if (system != null) system.OnCast(ctx);
            }
            catch (System.Exception ex)
            {
                DSDebug.Verbose("[AbilitySystem] cast " + e.Id + " " + ex.Message);
            }

            // v0.59.41：Move 类此前只挂范围减速/伤害，单位的 current_position 一步没动——
            // "短距闪现"不躲伤害、"瞬步"不进身、"大挪移"挪不动人。这里在系统结算后统一搬人。
            // 系统自己搬过的（174 换位）在 AbilityShift.ShouldShift 里白名单排除，0.6s 冷却兜底去重。
            if (e.EffectKind == AbilityEffectKind.Move)
            {
                try { AbilityShift.ShiftForAbility(pCaster, target, center, e); }
                catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] shift " + e.Id + " " + ex.Message); }
            }

            if (state != null)
            {
                state.CastCount++;
                state.LastCastAt = Time.realtimeSinceStartup;
            }
            return true;
        }

        /// <summary>受击命中回调：把攻击者当前持有的超能子系统通知到命中目标（阶段 1 承接层入口）。
        /// 基类 <see cref="AbilitySystem.OnHit"/> 默认为空，专属命中表现由覆写条目实现；本入口不触发任何伤害/状态结算。</summary>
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
            }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] notifyHit " + ex.Message); }
        }
    }
}
