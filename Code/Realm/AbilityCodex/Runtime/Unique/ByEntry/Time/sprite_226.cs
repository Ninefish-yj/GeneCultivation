
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReverseFlowSystem : AbilitySystem
    {
        internal ReverseFlowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage * 0.4f, 0.9f);
            // Utility 语义：时间倒流让整片战场的站位逆行重排
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 12);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f + pCtx.Stage * 0.1f);
        }
    }
}
