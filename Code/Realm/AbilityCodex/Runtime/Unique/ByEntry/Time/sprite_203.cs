
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S203System : AbilitySystem
    {
        internal S203System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            bool frail = pCtx.Target == null || !pCtx.Target.isAlive() || pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (frail ? 6.5f : 5f) + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
            // 非阶段差异：对手已衰弱则衰老加剧，否则抽取其生机补己
            if (frail)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            else
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.012f));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
