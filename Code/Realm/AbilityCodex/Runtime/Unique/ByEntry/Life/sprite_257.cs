
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FlowerSeaSystem : AbilitySystem
    {
        internal FlowerSeaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            // 荒原上绽开一片花海，追兵沉进花香里
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.5f, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f + pCtx.Stage * 0.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.7f);
            if (pCtx.Target != null && pCtx.Target.isAlive())
            {
                // 追得最近的那个陷得最深：定在原地闻花
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 2.4f, "weakened", 2.4f + pCtx.Stage * 0.4f);
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f);
            }
            if (pCtx.Stage >= 3)
                // 花香熏得他自己也头晕
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
