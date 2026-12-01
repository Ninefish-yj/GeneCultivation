using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GeckoClingSystem : AbilitySystem
    {
        internal GeckoClingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);

            if (dist < 2.2f)
            {
                // 贴着墙也被贴了身：蹬住墙面把人踹开，自己借力错开
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f + pCtx.Stage * 0.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            }
            else
            {
                // 无人贴身：倒挂游走，缩起身形，让下面的人摸不着
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
            }

            // 吸附力会粘住他自己，手指越来越难张开
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f + pCtx.Stage * 0.5f);
        }
    }
}
