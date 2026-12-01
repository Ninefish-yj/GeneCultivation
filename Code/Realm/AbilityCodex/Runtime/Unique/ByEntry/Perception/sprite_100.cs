
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class KeenSightSystem : AbilitySystem
    {
        internal KeenSightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：先把"最不对劲的那个"记住。记的过程本身就要付出专注。
            bool locked = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !locked) AbilityKit.Mark(pCtx, pCtx.Target);

            // 一眼扫过，所有人的破绽都露在外面，他自己则先立于不败。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "weakened", 2.5f + pCtx.Stage * 0.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);

            if (!locked) return;

            // 第二段：锁定兑现——被记住的那个人，破绽被放大到没法回避。
            float focus = hasTarget && pCtx.Target.getHealthRatio() < 0.5f ? 1.45f : 1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f * focus);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
        }
    }
}
