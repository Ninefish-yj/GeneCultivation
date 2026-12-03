using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HeartstringSystem : AbilitySystem
    {
        internal HeartstringSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.3f, 6.5f);
            // 本就心虚的人，一拨就断
            bool cracked = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.6f;
            float depth = cracked ? 1.6f : 1f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (3.5f + pCtx.Stage) * depth);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (cracked ? 0.18f : 0.10f));

            if (cracked)
            {
                // 跪地痛哭，把藏了多年的事全倒出来
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.8f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }

            // 拨动别人的心弦，自己的心也跟着颤
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 3.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
