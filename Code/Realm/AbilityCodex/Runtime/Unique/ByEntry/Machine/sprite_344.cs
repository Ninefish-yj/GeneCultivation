
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AlloyBoneSystem : AbilitySystem
    {
        internal AlloyBoneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 合金骨：沉重换防御，落地时把周围拖慢
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f), "slowness", 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
