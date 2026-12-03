using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ThoughtStormSystem : AbilitySystem
    {
        internal ThoughtStormSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 思虑越重（气血越足）的人，被风暴搅得越乱
            bool overload = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() > 0.75f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.6f + pCtx.Stage * 0.6f) * (overload ? 1.3f : 1f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);

            // 风暴有时会倒卷回来，把他自己一起卷进去
            if (UnityEngine.Random.value < 0.45f)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);

            if (overload)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
    }
}
