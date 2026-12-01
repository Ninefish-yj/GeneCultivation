using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BindingWillSystem : AbilitySystem
    {
        internal BindingWillSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            // 意志（以气血为凭）越强，挣脱越快
            float will = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 0.5f;
            float hold = (2.6f + pCtx.Stage * 0.8f) * (1.3f - will * 0.6f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", hold);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            // 屏息凝神让他自己缺氧
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "weakened", 3f + pCtx.Stage);

            // 已经贴到身前的人，连呼吸都被掐住，僵直更深一层
            float dist = pCtx.Target != null
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Center) : 99f;
            if (dist <= 2.2f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 1.2f + pCtx.Stage * 0.3f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }
    }
}
