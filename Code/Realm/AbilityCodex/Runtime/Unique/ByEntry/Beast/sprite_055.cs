using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MantisBladeSystem : AbilitySystem
    {
        internal MantisBladeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 护腕磕开之后，斜着挑进去才见血
            bool weakPoint = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.55f;

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                damage * ((weakPoint ? 0.3f : 0.2f) + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, weakPoint ? 1.6f : 1.0f);

            if (weakPoint)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            // 刃化时经脉被撑开，用后手臂痉挛得伸不直
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
