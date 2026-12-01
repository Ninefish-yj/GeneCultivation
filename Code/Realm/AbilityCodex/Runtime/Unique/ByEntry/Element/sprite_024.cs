
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GaleEdgeSystem : AbilitySystem
    {
        internal GaleEdgeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float blade = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            float wide = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 把气流压成薄刃斩出：贴地掠过，斩断一排荆棘。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, damage * (0.26f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "stunned", 1.2f + pCtx.Stage * 0.35f);

            // 刃锋扫过的地方，挡路的人被削得后退
            int cut = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, wide, 1.3f);
            if (cut > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "slowness", 2.5f);

            // 每次挥刃肺部都被高速气流划伤
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
