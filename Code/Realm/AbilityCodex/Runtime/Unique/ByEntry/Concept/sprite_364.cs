
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilenceSystem : AbilitySystem
    {
        internal SilenceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.8f, 8.5f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.8f, 1f, true);
            int pushed = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
            if (pushed > 0)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.6f, 7.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }
}
