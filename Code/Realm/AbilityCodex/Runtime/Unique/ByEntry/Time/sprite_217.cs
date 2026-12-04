
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StasisFieldSystem : AbilitySystem
    {
        internal StasisFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Control 语义：停滞领域，硬控 + 减速分层
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.75f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            // 非阶段差异：重伤者在停滞中彻底僵直
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "frozen", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
