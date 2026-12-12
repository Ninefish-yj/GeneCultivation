using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>焚天（第七律）：自上而下的全域灼落，落地成焦土，人被推开也被点燃。</summary>
    internal sealed class SkyBurnSystem : AbilitySystem
    {
        private const float PushCells = 2.0f;

        internal SkyBurnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            Vector2 center = pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 4f, 7f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, radius, damage);
            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.85f);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
            AbilityKit.Knockback(caster, center, radius, PushCells);
        }
    }
}
