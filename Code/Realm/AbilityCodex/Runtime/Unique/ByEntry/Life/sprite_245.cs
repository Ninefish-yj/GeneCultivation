
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LifeDrainSystem : AbilitySystem
    {
        internal LifeDrainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.05f), 1.2f, 6.5f);
            bool fresh = !AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            // 第二次按住同一个人，抽得更狠：生命线已经接上了
            float drain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry)
                * (0.16f + pCtx.Stage * 0.04f) * (fresh ? 1f : 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, drain);
            AbilityKit.SelfHeal(pCtx.Caster, drain * 0.55f);
            if (fresh)
            {
                // 先接上一条线，下一击才能抽干
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.4f);
                if (pCtx.Stage >= 3)
                    // 抽来的生命带着杂质，用后隐隐作呕
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f);
            }
        }
    }
}
