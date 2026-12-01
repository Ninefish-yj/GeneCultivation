
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GhostStepSystem : AbilitySystem
    {
        internal GhostStepSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            // 幽步是真实位移：先飘到目标身侧，再震开周围的敌人
            bool shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.5f);
            // 没能飘成（被圣物困住）时退回养魂，攒一口气
            if (!shifted)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }
    }
}
