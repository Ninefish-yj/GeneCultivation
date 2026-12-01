
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ThreadOfFateSystem : AbilitySystem
    {
        internal ThreadOfFateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool seen = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.Mark(pCtx, pCtx.Target);
            // 拨动命运线：把场上站位重排，等于让敌人"改道"。
            int moved = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            if (seen && moved > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
