
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HeavenlyTribulationSystem : AbilitySystem
    {
        internal HeavenlyTribulationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 雷数与他的决绝程度成正比：血越少、越不要命，天穹裂开的雷就越多。
            float resolve = 1f - pCtx.Caster.getHealthRatio();
            int bolts = Mathf.Clamp(1 + Mathf.RoundToInt(resolve * 4f) + (pCtx.Stage >= 2 ? 1 : 0), 1, 6);
            for (int i = 0; i < bolts; i++)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.12f + i * 0.03f));

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.3f);
            // 粗雷劈地，把人掀开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 1.6f, 1.2f);
            // 天雷认主：每引一道，都在他自己身上留一道焦痕
            AbilityKit.SelfStatus(pCtx.Caster, "burning", 2f + bolts * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }
}
