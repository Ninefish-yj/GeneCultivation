
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MasterOfFateSystem : AbilitySystem
    {
        internal MasterOfFateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 2f, 10f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
            // 主宰一瞬：随意安排众人的位置与结局。
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            if (pCtx.Caster.getHealthRatio() > 0.5f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            else
                // 他自己也被命运称量，此刻只能先护住自身。
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f);
        }
    }
}
