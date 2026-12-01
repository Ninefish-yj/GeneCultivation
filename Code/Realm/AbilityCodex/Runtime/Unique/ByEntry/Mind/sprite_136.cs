using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DoubtSystem : AbilitySystem
    {
        internal DoubtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f + pCtx.Stage * 0.5f);

            // 自信者被戳破的那一下最痛；本就动摇的人只是更慢
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() > 0.8f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.5f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "stunned", 1.1f);
            // 疑虑回流，他自己也会愣住一瞬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.9f);
        }
    }
}
