
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SoulReapSystem : AbilitySystem
    {
        internal SoulReapSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 9f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f);
            // 收割濒死者，一刀能多收几缕魂
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.35f)
                damage *= 2f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + 0.05f * pCtx.Stage));
            if (marked)
            {
                // 收到预留下的魂记，收割会额外定住并反哺自己
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
        }
    }
}
