
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FatedDuelSystem : AbilitySystem
    {
        internal FatedDuelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f);
            // 把双方拉入场中，位置重排——只准凭武艺决胜。
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0.5f;
            if (theirs > mine)
                // 强者被宿命压制，双方被拉平。
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
