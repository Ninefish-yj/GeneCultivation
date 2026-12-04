
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ShrinkDistanceSystem : AbilitySystem
    {
        internal ShrinkDistanceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            float gap = hasTarget
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            // 远：把中间的路折叠起来，自己跨过去；近：折点就在脚下，改成把折缝掀开
            bool shifted = false;
            if (gap > 2.6f)
            {
                try { shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S167] fold " + ex.Message); }
            }

            Vector2 at = shifted && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, shifted ? 1.9f : 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SpawnField(pCtx, radius, 2.2f + pCtx.Stage * 0.4f, 1f);

            if (shifted)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            else
            {
                // 折不动路，反被折缝硌住：自己先慢下来
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
