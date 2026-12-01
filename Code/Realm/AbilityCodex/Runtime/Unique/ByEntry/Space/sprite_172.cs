
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FlashStepSystem : AbilitySystem
    {
        internal FlashStepSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            float gap = hasTarget
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            bool stepped = false;
            try { stepped = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S172] flash step " + ex.Message); }

            Vector2 at = stepped && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2f);

            if (hasTarget && gap <= radius * 1.6f)
            {
                // 贴脸瞬步：跨过去的瞬间就到了背后，追击一击
                AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 0.9f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.6f + pCtx.Stage * 0.3f);
            }
            else
            {
                // 远距离起跳：只留下几道逐渐消散的残影
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.8f);
                AbilityKit.Knockback(pCtx.Caster, at, radius, 0.9f);
            }

            if (pCtx.Stage >= 3)
            {
                // 连跳撕裂平衡神经，落地就晃
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.2f);
            }
        }
    }
}
