using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>焚风（第三律）：推进的灼热气浪，点燃并削弱，同时把人推开。</summary>
    internal sealed class BurningWindSystem : AbilitySystem
    {
        private const float WeakSeconds = 3.5f;
        private const float PushCells = 1.4f;

        internal BurningWindSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            Vector2 center = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 2f, 6f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, radius, damage * 0.65f);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
            AbilityKit.AreaStatus(caster, center, radius, "weakened", WeakSeconds);
            AbilityKit.Knockback(caster, center, radius, PushCells);
        }
    }
}
