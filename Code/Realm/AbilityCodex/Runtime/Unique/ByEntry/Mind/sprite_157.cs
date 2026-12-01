using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PossessionSystem : AbilitySystem
    {
        internal PossessionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            // 意志被磨穿的人才挤得进去
            bool weakWilled = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.4f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.4f + pCtx.Stage * 0.5f) * (weakWilled ? 1.8f : 1f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);

            if (weakWilled && pCtx.Target != null)
            {
                // 真的换了个身体：两个躯体在场上对调
                AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            }
            else
            {
                // 被挤出来的那一瞬，他自己的意识散了
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f + pCtx.Stage * 0.5f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            }

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);

            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f);
        }
    }
}
