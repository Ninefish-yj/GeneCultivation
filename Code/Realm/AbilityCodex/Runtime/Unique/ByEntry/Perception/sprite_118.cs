
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IntimidateSystem : AbilitySystem
    {
        internal IntimidateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            float low = pCtx.Caster.getHealthRatio() < 0.5f ? 1.3f : 1f;

            // 目光一沉，先压住的是胆气，再把人推得往后退。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.4f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f + pCtx.Stage * 0.25f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f * low);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);

            // 威压同样压迫他自己：心跳加速，久久平不下来。
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }
}
