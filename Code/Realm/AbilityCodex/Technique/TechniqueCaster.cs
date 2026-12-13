using Code.Combat.Fx;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式施放：校验前置途径、境界与冷却，付代价，然后走既有演出与结算管线。
    /// 不复制第二套结算——把招式折成一次性目录条目，交给 <see cref="AbilityCodexShow"/> 与 <see cref="AbilityKit"/>。
    /// </summary>
    public static class TechniqueCaster
    {
        /// <summary>留场的最低境界：六阶起才有场域雏形，五阶以下只有落点。</summary>
        internal const int FieldRealmGate = 6;

        public static bool Cast(Actor pCaster, TechniqueDef pDef, Actor pTarget, out string pReason)
        {
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (pDef == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            if (!TechniqueDb.CanUse(pCaster, pDef))
            {
                pReason = CultivationData.GetRealmTier(pCaster) < pDef.RequireRealmTier
                    ? "境界不足"
                    : "未持有该招式的前置途径";
                return false;
            }

            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, pDef.Id);
            float now = Time.realtimeSinceStartup;
            if (state != null && pDef.Cooldown > 0f && state.LastCastAt > 0f
                && now - state.LastCastAt < pDef.Cooldown)
            {
                pReason = "冷却中";
                return false;
            }

            float hpRatio = AbilityKit.HealthCostRatio(pDef.ToEntry());
            if (hpRatio > 0f && pCaster.getHealthRatio() <= hpRatio + 0.12f)
            { pReason = "气血不足，无法支付代价"; return false; }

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
            bool isField = pDef.Kind == TechniqueId.Field && pDef.Duration > 0f
                && pDef.RequireRealmTier >= FieldRealmGate;
            AbilitySystem fieldSystem = isField
                ? new TechniqueFieldSystem(entry, pDef, fieldRadius)
                : null;

            var ctx = new AbilityCastContext(pCaster, target, center, entry, fieldSystem, state, stage);

            AbilityCostEngine.Pay(pCaster, entry);

            // 演出先行，结算紧随：与途径释放保持同一顺序。
            // 像素层优先（当前只接线「燎刃」一条，见 PxTechniqueTable）；表里没有或未起层则回退既有四拍图元。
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

            // 途径常驻显化的登记点：只在真正参与战斗的单位上登记，不做全单位轮询。
            try { Code.Combat.Fx.PxPassiveFx.Track(pCaster); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] track " + ex.Message); }

            try { AbilityKit.ExecuteDefault(ctx); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[Technique] resolve " + ex.Message); }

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

            if (state != null)
            {
                state.CastCount++;
                state.LastCastAt = now;
            }
            return true;
        }
    }
}
