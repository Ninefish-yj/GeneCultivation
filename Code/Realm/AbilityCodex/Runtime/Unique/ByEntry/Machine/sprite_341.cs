
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MagneticRailSystem : AbilitySystem
    {
        internal MagneticRailSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 磁轨：先把自己弹射出去，落点再产生撞击与震开
            bool shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 impact = shifted ? pCtx.Caster.current_position : pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.5f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, impact, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, impact, radius, "stunned", 1.2f);
            AbilityKit.Knockback(pCtx.Caster, impact, radius, shifted ? 3.2f : 2f);
        }
    }
}
