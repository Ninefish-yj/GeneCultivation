
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MassBlindSystem : AbilitySystem
    {
        internal MassBlindSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);

            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.2f);

            // 看不见的人会互相撞在一起：位置被打乱，阵型自己就散了。
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);

            // 群体幻象反噬巨大，他自己也会眼前发黑、站不稳。
            if (pCtx.Caster.getHealthRatio() < 0.45f)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 0.8f);
        }
    }
}
