
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FortuneTurnSystem : AbilitySystem
    {
        internal FortuneTurnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0.5f;
            // 只有处于劣势时才谈得上"时来运转"。
            if (mine < theirs)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.03f);
            }
            else
            {
                // 己方已占优，反转反而把敌人推向绝境。
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }
}
