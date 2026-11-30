
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>铁布衫：以气绷身，硬到能反弹刀锋；代价是关节锁死、自己迈不开步。</summary>
    internal sealed class IronShirtSystem : AbilitySystem
    {
        internal IronShirtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float hpRatio = pCtx.Caster.getHealthRatio();
            float hold = Mathf.Max(2f, pCtx.Entry.Duration) + pCtx.Stage * 0.6f;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4.5f);

            // 越是力竭越咬牙绷紧：硬撑更久，也更容易把人弹开（与 Stage 无关的分支）
            bool clenching = hpRatio < 0.55f;
            if (clenching) hold *= 1.25f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", hold);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f + pCtx.Stage * 0.8f);
            AbilityKit.SpawnField(pCtx, radius, hold * 0.8f, 1f);

            if (clenching)
            {
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius + 0.6f, 1.2f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.72f, 0.16f + pCtx.Stage * 0.03f);
        }
    }
}
