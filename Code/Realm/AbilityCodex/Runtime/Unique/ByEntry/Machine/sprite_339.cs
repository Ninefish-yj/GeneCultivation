
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ConductionSystem : AbilitySystem
    {
        internal ConductionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 电流：先沿金属爬满主目标，再顺着标记跳到下一段
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            bool chained = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            float dmg = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (chained ? 0.2f : 0.12f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, dmg);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (chained)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, 2.5f, dmg * 0.8f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 2.2f, "burning", 2f);
            }
        }
    }
}
