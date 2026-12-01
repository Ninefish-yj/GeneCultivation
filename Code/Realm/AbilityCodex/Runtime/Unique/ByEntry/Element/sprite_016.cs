
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SaltErosionSystem : AbilitySystem
    {
        internal SaltErosionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 自身血液盐分失衡：越渴，析出的盐晶越狠。
            float thirst = 1f - pCtx.Caster.getHealthRatio();

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.12f + thirst * 0.10f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            // 刃上裂纹扩开，握刀的人被震得脱手
            if (thirst > 0.4f)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 0.7f);

            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            // 把析出的盐吞回去续命，伤口却更难合
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + thirst * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
