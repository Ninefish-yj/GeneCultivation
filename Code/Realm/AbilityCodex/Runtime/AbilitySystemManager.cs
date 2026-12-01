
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
            bool selfCentered = e.EffectKind == AbilityEffectKind.Heal
                || e.EffectKind == AbilityEffectKind.Shield
                || e.EffectKind == AbilityEffectKind.Buff
                || (e.EffectKind == AbilityEffectKind.Utility
                    && (e.Pattern == AbilityFxPattern.Buff || e.Pattern == AbilityFxPattern.Field));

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
                technique = AbilityCodexIdentity.GetTechnique(pCaster);
                if (technique != TechniqueId.None)
                    techniqueSkill = AbilityCodexTechniques.SkillAt(e.Id, technique, stage - 1);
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

            AbilityCodexFx.Play(pCaster, center, e, target, stage, techniqueSkill, variantPlan);

            // 终极技特效不再随普通超能施法白送：此前 ClimaxFxFor + PlayUltimateExternalFrame
            // 会让 9 阶以上角色每次施法都附带终极技演出，绕过 CombatThreat/CanUse 的冷却与门槛。
            // 终极技现在只由 CombatBrain → CombatMoveDirector.Execute 独立触发。

            try
            {
                if (system != null) system.OnCast(ctx);
            }
            catch (System.Exception ex)
            {
                DSDebug.Verbose("[AbilitySystem] cast " + e.Id + " " + ex.Message);
            }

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
                return mult;
            }
            catch (System.Exception ex) { DSDebug.Verbose("[AbilitySystem] notifyStruck " + ex.Message); return 1f; }
        }
    }
}
