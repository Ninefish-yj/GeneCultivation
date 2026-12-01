
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class OutOfPhaseSystem : AbilitySystem
    {
        internal OutOfPhaseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            // 非阶段差异：错位的残影若被敌人锁定，下次攻击会穿透并反噬
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3.5f);
        }
    }
}
