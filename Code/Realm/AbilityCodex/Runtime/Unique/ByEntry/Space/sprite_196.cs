
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WorldGateSystem : AbilitySystem
    {
        internal WorldGateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 门是稳定的通道：援兵真的会从门里过来
            int count = pCtx.Caster.getHealthRatio() < 0.5f ? 2 : 1;
            Vector2? at = hasTarget
                ? pCtx.Caster.current_position + (pCtx.Target.current_position - pCtx.Caster.current_position) * 0.5f
                : (Vector2?)null;
            try { Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, at); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S196] world gate " + ex.Message); }

            AbilityKit.SpawnField(pCtx, radius, 7f + pCtx.Stage, 1f);

            // 自己也能从这扇门迈过去
            bool crossed = false;
            try { crossed = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S196] gate step " + ex.Message); }

            Vector2 gate = crossed && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            // 门框撑开时把挡在门口的人推开，通道才通
            AbilityKit.Knockback(pCtx.Caster, gate, radius, 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, gate, radius, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, crossed ? "dodge" : "slowness", 2.4f);

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, gate, radius, "stunned", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 门里的人流不断：同门的人被治好，门口的敌人被堵着
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
