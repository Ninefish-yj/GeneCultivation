using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WillLockSystem : AbilitySystem
    {
        internal WillLockSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            // 意志坚强者锁不住那么久，但被压得更虚
            float will = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 0.5f;
            bool stubborn = will > 0.65f;
            float lockDur = stubborn ? 2f + pCtx.Stage * 0.4f : 3.4f + pCtx.Stage * 0.8f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", lockDur);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened",
                (3f + pCtx.Stage) * (stubborn ? 1.6f : 1f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);

            // 锁住别人，自己的开关也跟着关了
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
            if (stubborn)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);

            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "frozen", 1.2f);
        }
    }
}
