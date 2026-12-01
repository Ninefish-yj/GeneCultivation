
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>兽皮：皮肉粗厚，钝击砸上来只留一片白痕；厚到连冷热都觉不出。</summary>
    internal sealed class BeastHideSystem : AbilitySystem
    {
        internal BeastHideSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float hpRatio = pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f);

            float hard = 4.5f + pCtx.Stage * 1.2f;
            if (hpRatio < 0.5f) hard += 1.5f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", hard);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + (1f - hpRatio) * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f + pCtx.Stage * 0.4f);

            // 皮太厚，触觉与体温都迟钝了
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.4f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.78f, 0f);
        }
    }
}
