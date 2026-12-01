
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeconstructSystem : AbilitySystem
    {
        internal DeconstructSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 解构：已标弱点的一击必中要害，未标记则先记下结构
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            bool weakPoint = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            float dmg = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weakPoint ? 0.45f : 0.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, dmg);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (weakPoint)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, 2f, dmg * 0.4f);
        }
    }
}
