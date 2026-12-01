
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GearHeartSystem : AbilitySystem
    {
        internal GearHeartSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 齿轮心：以缺失气血换取稳定动力，并铺一个持续供能的场
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.1f));
            AbilityKit.SpawnField(pCtx, 2f, 3f + pCtx.Stage * 0.4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.012f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.5f);
        }
    }
}
