using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DreadSystem : AbilitySystem
    {
        internal DreadSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 7f);
            // 血越少的人，恐惧的幻象越具体
            bool terror = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.45f;

            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.6f + pCtx.Stage * 0.5f) * (terror ? 1.5f : 1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            // 尖叫着连连后退：幻象把人真的推离原地
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, (terror ? 2.6f : 1.8f) + pCtx.Stage * 0.2f);
            // 恐惧的画面烙进他自己脑海
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f);

            if (terror)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.8f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
