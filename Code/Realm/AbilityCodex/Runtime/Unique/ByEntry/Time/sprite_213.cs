
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class InstantAgeSystem : AbilitySystem
    {
        internal InstantAgeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 非阶段差异：对手本就衰弱时一瞬老朽，否则被强行抽走生机
            bool frail = pCtx.Target == null || !pCtx.Target.isAlive() || pCtx.Target.getHealthRatio() < 0.55f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (frail ? 7f : 6f) + pCtx.Stage * 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.6f);
            if (frail)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            else
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.012f));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
