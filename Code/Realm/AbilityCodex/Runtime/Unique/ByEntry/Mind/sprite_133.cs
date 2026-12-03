using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TranquilitySystem : AbilitySystem
    {
        internal TranquilitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.5f, 8f);
            // 暴怒到伤重的人最难安抚，需要更深的压制——非 Stage 分支
            bool frantic = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.5f;
            float depth = frantic ? 1.5f : 1f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (4f + pCtx.Stage * 0.6f) * depth);
            // 安抚是双向的：周围同伴的神伤也被抹平
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius * 0.8f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + pCtx.Stage * 0.02f));
            // 抚平别人的心，自己的心先乱
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f + pCtx.Stage * 0.4f);

            if (frantic)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f + pCtx.Stage * 0.4f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }
}
