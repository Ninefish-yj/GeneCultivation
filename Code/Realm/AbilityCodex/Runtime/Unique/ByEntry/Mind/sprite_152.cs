using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MemoryWipeSystem : AbilitySystem
    {
        internal MemoryWipeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            // 精神已经被磨薄的人，重要的记忆一扯就碎
            float vitality = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 0.5f;
            bool deep = vitality < 0.5f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened",
                (4f + pCtx.Stage * 0.8f) * (deep ? 1.5f : 1f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (deep ? 0.14f : 0.08f));

            if (deep)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
                // 忘了自己原本的步法，脚就钉在原地
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.4f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }

            // 抹掉的记忆会来他梦里找他
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
                // 认知缺口越撕越大，人连脚步都找不到节奏
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 4.5f);
            }
        }
    }
}
