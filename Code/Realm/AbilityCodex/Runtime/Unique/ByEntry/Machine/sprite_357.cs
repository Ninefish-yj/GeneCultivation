
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RemoteControlSystem : AbilitySystem
    {
        internal RemoteControlSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 遥控：先接管目标，再借它的机械惯性把它按在原地
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool hijacked = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            float stun = hijacked ? 3f : 1.8f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", stun);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hijacked ? 2.2f : 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (hijacked ? 0.2f : 0.1f));
        }
    }
}
