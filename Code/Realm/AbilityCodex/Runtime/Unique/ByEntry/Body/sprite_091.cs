
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>裂地击：双拳砸地，石板轰然开裂，追兵脚下踩空；反震让双臂骨裂。</summary>
    internal sealed class EarthSplitSystem : AbilitySystem
    {
        internal EarthSplitSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 9f);

            // 地形改写：地面真的裂开，不是只掉一层血
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center,
                AbilityKit.ElementOf(pCtx.Entry.Series), 0.9f);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.3f, "slowness", 2f + pCtx.Stage);

            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
        }
    }
}
