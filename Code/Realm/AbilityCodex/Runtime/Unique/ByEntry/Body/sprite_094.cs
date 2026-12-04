using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>撑天柱：身体拔高数丈顶住横梁，骨架撑开的力道把人顶出去；代价是全身骨裂。</summary>
    internal sealed class SkyPillarSystem : AbilitySystem
    {
        internal SkyPillarSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            float hold = 3.5f + pCtx.Stage;

            AbilityKit.SpawnField(pCtx, radius, hold, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.01f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.5f + pCtx.Stage * 0.3f);

            // 双脚扎根才撑得住：一扎根就挪不动了（非 Stage 的位移代价）
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
        }
    }
}
