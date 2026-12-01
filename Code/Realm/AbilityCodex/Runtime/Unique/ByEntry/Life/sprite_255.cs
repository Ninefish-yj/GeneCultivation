
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SharedFateSystem : AbilitySystem
    {
        internal SharedFateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool onBody = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = onBody ? pCtx.Target.current_position : pCtx.Center;
            float radius = onBody ? 2.6f : Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!linked)
            {
                // 先把生命线接上，这一下只是系扣
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "weakened", 3f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage * 0.5f);
                return;
            }
            // 线绷紧的一瞬：伤敌就是伤己
            AbilityKit.AreaDamage(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.20f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 0.8f + pCtx.Stage * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.5f);
        }
    }
}
