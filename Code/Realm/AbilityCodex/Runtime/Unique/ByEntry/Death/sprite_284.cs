
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WitherAndBloomSystem : AbilitySystem
    {
        internal WitherAndBloomSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            // 半枯半荣：一半身子干瘪迟缓，另一半疯狂增生暴走
            if (UnityEngine.Random.value < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "rage", 3f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }
    }
}
