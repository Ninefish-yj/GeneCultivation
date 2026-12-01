using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AmnesiaSystem : AbilitySystem
    {
        internal AmnesiaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            // 心神已疲的人，最近的记忆一扯就断
            bool blank = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.5f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.8f + pCtx.Stage * 0.5f) * (blank ? 1.5f : 1f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);

            if (blank)
            {
                // 连「我为什么站在这儿」都忘了，站位与目标一起乱掉
                AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 6);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.4f);
            }

            // 抹掉的记忆飘进他自己脑中
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
            // 记忆缺口越撕越大，周围人的站位也跟着错乱
            if (pCtx.Stage >= 3)
                AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius * 0.7f, 5);
        }
    }
}
