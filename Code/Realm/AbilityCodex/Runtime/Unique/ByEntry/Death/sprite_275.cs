
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S275System : AbilitySystem
    {
        internal S275System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            // 尸体越新鲜、附近死气越重，站起来的尸变体越多
            int count = 1 + (pCtx.Stage >= 2 ? 1 : 0);
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f)
                count += 1;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            // 驱使亡者让他自己也沾上死气
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
        }
    }
}
