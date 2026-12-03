using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WordOfTruthSystem : AbilitySystem
    {
        internal WordOfTruthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.3f, 6.5f);
            // 心虚的人被真言烧得最狠
            bool guilty = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.55f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened",
                (3f + pCtx.Stage) * (guilty ? 1.5f : 1f));

            if (guilty)
            {
                // 吐出的全是实话，实话比刀更伤人
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.20f + pCtx.Stage * 0.05f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.3f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }

            // 真言也约束他自己
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f + pCtx.Stage * 0.4f);
            // 被真言钉在原地，话没说完走不了
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
