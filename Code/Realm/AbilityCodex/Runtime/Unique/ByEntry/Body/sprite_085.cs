
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>换血：隔空把自己的血与对方对流，稀释对方体力；血亏的一方会被反稀释。</summary>
    internal sealed class BloodExchangeSystem : AbilitySystem
    {
        internal BloodExchangeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 1f;

            // 血量悬殊时反被稀释，换进来的异血先毒了自己（对比分支，非 Stage）
            bool diluted = pCtx.Target != null && mine < theirs - 0.1f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (diluted ? 0.08f : 0.16f));

            if (diluted)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 3f + pCtx.Stage);
            else
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));

            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }
}
