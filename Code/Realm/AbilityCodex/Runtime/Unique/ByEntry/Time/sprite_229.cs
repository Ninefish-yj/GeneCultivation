
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SamsaraEyeSystem : AbilitySystem
    {
        internal SamsaraEyeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            // 非阶段差异：先看穿轮回留下因果印，下一次直击命门
            bool cycle = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * ((cycle ? 0.35f : 0.25f) + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f + pCtx.Stage * 0.5f);
            if (cycle)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            else
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
