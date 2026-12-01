
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MagneticPolesSystem : AbilitySystem
    {
        internal MagneticPolesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float tight = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            float wide = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 满地铁钉被无形的手唤起，先震开近身的人，再齐刷刷射向同一方向。
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, tight * 1.2f, 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight, damage * (0.22f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "stunned", 1.4f + pCtx.Stage * 0.5f);

            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, wide, 0.9f);
            }

            // 自身同步带上同极磁性：从此夹不起一块铁，也压不住自己的手
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }
}
