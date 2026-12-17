using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式施放：校验前置途径、境界与冷却，付代价，然后走既有演出与结算管线。
    /// 不复制第二套结算——把招式折成一次性目录条目，交给 <see cref="AbilityCodexShow"/> 与 <see cref="AbilityKit"/>。
    /// 动作层：近战类出手前做「蓄力回拉 → 前探」的本体补间，位移类在落位后补一次闪身回位；
    /// 结算期间置 <see cref="ResolvingTechnique"/>，命中回调据此对受击者施加受击姿态（见 CombatImpactPose）。
    /// </summary>
    public static class TechniqueCaster
    {
        /// <summary>留场的最低境界：六阶起才有场域雏形，五阶以下只有落点。</summary>
        internal const int FieldRealmGate = 6;

        /// <summary>技巧结算中（含范围伤害回调的同步窗口）；只有这段时间里的命中才套受击姿态。</summary>
        internal static bool ResolvingTechnique;

        public static bool Cast(Actor pCaster, TechniqueDef pDef, Actor pTarget, out string pReason)
        {
            return Core(pCaster, pDef, pTarget, false, out pReason);
        }

        /// <summary>演武演示专用：跳过途径/境界/冷却/代价校验，只播演出与动作，不结算伤害。</summary>
        internal static bool CastDemo(Actor pCaster, TechniqueDef pDef, Actor pTarget, out string pReason)
        {
            return Core(pCaster, pDef, pTarget, true, out pReason);
        }

        private static bool Core(Actor pCaster, TechniqueDef pDef, Actor pTarget, bool pDemo, out string pReason)
        {
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (pDef == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            if (!pDemo && !TechniqueDb.CanUse(pCaster, pDef))
            {
                pReason = CultivationData.GetRealmTier(pCaster) < pDef.RequireRealmTier
                    ? "境界不足"
                    : "未持有该招式的前置途径";
                return false;
            }

            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, pDef.Id);
            float now = Time.realtimeSinceStartup;
            if (!pDemo && state != null && pDef.Cooldown > 0f && state.LastCastAt > 0f
                && now - state.LastCastAt < pDef.Cooldown)
            {
                pReason = "冷却中";
                return false;
            }

            if (!pDemo)
            {
                float hpRatio = AbilityKit.HealthCostRatio(pDef.ToEntry());
                if (hpRatio > 0f && pCaster.getHealthRatio() <= hpRatio + 0.12f)
                { pReason = "气血不足，无法支付代价"; return false; }
            }

            Actor target = pTarget;
            if (target == null || target == pCaster || !target.isAlive())
                target = pCaster.attack_target as Actor;
            if (target == null || target == pCaster || !target.isAlive()) target = null;

            AbilityCodexEntry entry = pDef.ToEntry();
            // 场域类招式一律在自身脚下铺开（<see cref="AbilityAnchor"/> 的跟随口径之外再补一条）。
            bool selfCentered = AbilityAnchor.IsSelfCentered(entry) || entry.Pattern == AbilityFxPattern.Field;
            Vector2 center = selfCentered
                ? FxAnchors.Of(pCaster, pCaster.current_position)
                : target != null
                    ? FxAnchors.Of(target, target.current_position) + new Vector2(0f, 0.35f)
                    : FxAnchors.Of(pCaster, pCaster.current_position) + new Vector2(1f, 0.2f);

            int stage = 1;
            try { stage = AbilityCodexStages.StageOf(pCaster); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] stage " + ex.Message); }

            // 场域类不是一次性炸开：环撑开的这几秒里要持续续伤续火，否则环还在、人走进来没事。
            // 但"留场"是六阶起才有的事——《火本源论篇章》五：五阶以下只有落点，烧过就没了。
            // 门槛写死在这里，低阶哪怕填了 Duration 也只当落点打，不留持续域。
            float fieldRadius = Mathf.Max(pDef.Radius, 1.4f);
            bool isField = !pDemo && pDef.Kind == TechniqueId.Field && pDef.Duration > 0f
                && pDef.RequireRealmTier >= FieldRealmGate;
            AbilitySystem fieldSystem = isField
                ? new TechniqueFieldSystem(entry, pDef, fieldRadius)
                : null;

            var ctx = new AbilityCastContext(pCaster, target, center, entry, fieldSystem, state, stage);

            // ---------- 动作层：近战出手（蓄力回拉 → 前探） ----------
            bool isMelee = pDef.Kind == TechniqueId.Melee;
            bool isMobility = pDef.Kind == TechniqueId.Mobility;
            Vector2 posBefore = pCaster.current_position;
            if (isMelee) PlayMeleeStrike(pCaster, pDef, center);

            if (!pDemo) AbilityCostEngine.Pay(pCaster, entry);

            // 演出先行，结算紧随：与途径释放保持同一顺序。
            // 像素层优先（56 条技巧都在表里，见 PxTechniqueTable）；表里没有或未起层则回退既有四拍图元。
            bool pxShown = false;
            try { pxShown = Code.Combat.Fx.PxTechniqueFx.Show(ctx, pDef); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] pxfx " + ex.Message); }
            if (!pxShown)
            {
                try
                {
                    if (!TechniqueShow.Play(ctx, pDef)) AbilityCodexShow.Play(ctx);
                }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] show " + ex.Message); }
            }

            if (!pDemo)
            {
                // 途径常驻显化的登记点：只在真正参与战斗的单位上登记，不做全单位轮询。
                try { Code.Combat.Fx.PxPassiveFx.Track(pCaster); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] track " + ex.Message); }

                bool prevResolving = ResolvingTechnique;
                ResolvingTechnique = true;
                try { AbilityKit.ExecuteDefault(ctx); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] resolve " + ex.Message); }
                finally { ResolvingTechnique = prevResolving; }

                // 首跳已由上一步打全额，这里只登记驻留，后续跳由场域节拍补。
                if (isField)
                {
                    try
                    {
                        AbilityField field = AbilityKit.SpawnField(ctx, fieldRadius, pDef.Duration, 0.5f);
                        if (field != null) field.Element = "fire";   // 场域主元素快照，供后续判定与演出读
                    }
                    catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] field " + ex.Message); }
                }
            }

            // ---------- 动作层：位移类落位后的闪身回位 ----------
            if (isMobility) PlayMobilityJuke(pCaster, posBefore, center);

            if (state != null && !pDemo)
            {
                state.CastCount++;
                state.LastCastAt = now;
            }
            return true;
        }

        /// <summary>近战出手：朝目标方向做一段「回拉蓄力 → 前探 → 顿住 → 收步」的本体补间 + 出手一颤。</summary>
        private static void PlayMeleeStrike(Actor pCaster, TechniqueDef pDef, Vector2 pCenter)
        {
            try
            {
                Vector2 dir = pCenter - pCaster.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
                float dist = pDef.Pattern == AbilityFxPattern.Slash ? ActorMotion.SlashDist : ActorMotion.BurstDist;
                ActorMotion.Strike(pCaster, dir, dist);
                pCaster.startShake(0.12f, 0.045f, true, true);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] melee motion " + ex.Message); }
        }

        /// <summary>位移类：真的挪了位置就朝挪动方向补一次窜步，没挪动就朝目标反方向后撤半步。</summary>
        private static void PlayMobilityJuke(Actor pCaster, Vector2 pPosBefore, Vector2 pCenter)
        {
            try
            {
                Vector2 moved = pCaster.current_position - pPosBefore;
                Vector2 dir = moved;
                if (dir.sqrMagnitude < 0.04f)
                {
                    dir = pPosBefore - pCenter;
                    if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(-1f, 0f);
                }
                ActorMotion.Juke(pCaster, dir, ActorMotion.JukeDist);
                pCaster.startShake(0.10f, 0.035f, true, true);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] mobility motion " + ex.Message); }
        }
    }
}