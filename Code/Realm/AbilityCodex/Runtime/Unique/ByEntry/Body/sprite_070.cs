
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>自愈：皮肉蠕动着合拢，周围一丈都沾了生气；代价是掏空营养。</summary>
    internal sealed class SelfMendSystem : AbilitySystem
    {
        internal SelfMendSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);

            // 伤得越重长得越快，但耗得更狠（血量分支，非 Stage）
            bool torn = missing > 0.65f;
            float heal = pCtx.Caster.getMaxHealth() * (0.10f + missing * 0.18f + pCtx.Stage * 0.02f);
            if (torn) heal *= 1.4f;

            AbilityKit.SelfHeal(pCtx.Caster, heal);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage * 0.8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", (torn ? 4f : 2f) + pCtx.Stage * 0.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
