
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeRewindSystem : AbilitySystem
    {
        internal TimeRewindSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage * 0.5f, 0.9f);
            // 回溯把战场上的站位拉回原位（打散并重排）
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 10);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.15f + pCtx.Stage * 0.02f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.03f + pCtx.Stage * 0.01f));
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.9f);
        }
    }
}
