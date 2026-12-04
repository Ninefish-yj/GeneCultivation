
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SymbiosisSystem : AbilitySystem
    {
        internal SymbiosisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            bool linked = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = linked ? pCtx.Target.current_position : pCtx.Center;
            float radius = linked ? 2.6f : Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 8f);
            // 共生链接：把自己的一部分生机渡过去
            AbilityKit.AreaHeal(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.18f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.05f));
            if (linked)
            {
                // 链上就是一条命，标记它能顺着线找回去
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SpawnField(pCtx, 2.4f, 3.5f + pCtx.Stage, 1.1f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage * 0.8f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaHeal(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
