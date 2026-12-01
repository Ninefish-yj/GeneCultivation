
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReverseCauseSystem : AbilitySystem
    {
        internal ReverseCauseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 结果先于原因：先把位置换掉，冲击随后才到。
            bool swapped = AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
            int shifted = swapped ? 1 : AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.16f);
            if (shifted == 0)
                // 悖论没成立，他自己的因果也乱了。
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
        }
    }
}
