
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CorruptionSystem : AbilitySystem
    {
        internal CorruptionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f + pCtx.Stage);
            if (!marked)
            {
                // 先在目标身上埋下腐化的根，下一次才会烂成一片
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.25f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.25f, "slowness", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 3f);
        }
    }
}
