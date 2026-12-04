
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GravityWellSystem : AbilitySystem
    {
        internal GravityWellSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 在一点压出空间凹陷：井口凭空陷下去，周围的东西开始往下滑
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f);

            // 井口张开的一瞬，周围的东西先被拽得站不住
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hasTarget ? 1.4f : 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);

            if (!hasTarget)
            {
                // 空井：自己也站在井沿上，四肢发沉
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            // 井塌了：吸进去的东西被一口气甩回四周
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
        }
    }
}
