
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeStopSystem : AbilitySystem
    {
        internal TimeStopSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            // 非阶段差异：目标重伤时一秒的停滞足以直接定住
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
