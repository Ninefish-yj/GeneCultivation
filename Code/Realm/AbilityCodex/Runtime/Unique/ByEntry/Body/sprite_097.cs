using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>万钧：身重如山，一落足便地陷；悬空时反而轻得被人一推就走。</summary>
    internal sealed class UltimateWeightSystem : AbilitySystem
    {
        internal UltimateWeightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.5f, 8f);
            float inner = Mathf.Clamp(radius * 0.7f, 1.2f, 6f);

            // 悬空时借不到大地，份量全失（非 Stage 的状态分支）
            bool airborne = pCtx.Caster.isFlying();
            float weight = airborne ? 0.5f : 1f;

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f) * weight);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius,
                airborne ? 0.8f : 2.8f + pCtx.Stage * 0.4f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);

            if (!airborne)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
