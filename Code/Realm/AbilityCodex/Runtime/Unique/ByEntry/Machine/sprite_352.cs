
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EnergyBladeSystem : AbilitySystem
    {
        internal EnergyBladeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 能量刃：主斩之后顺着刃势再切一段，形成两段结算
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            bool charged = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            float dmg = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (charged ? 0.42f : 0.22f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, dmg);
            Vector2 edge = pCtx.Center + (pCtx.Center - pCtx.Caster.current_position).normalized * 1.5f;
            AbilityKit.AreaDamage(pCtx.Caster, edge, radius * 0.7f, dmg * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
        }
    }
}
