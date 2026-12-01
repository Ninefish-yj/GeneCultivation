
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SelfRepairSystem : AbilitySystem
    {
        internal SelfRepairSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 自动修复：缺口越大修得越多，并留一层自愈护盾
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.12f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, 2f, 3f + pCtx.Stage * 0.4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.015f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
        }
    }
}
