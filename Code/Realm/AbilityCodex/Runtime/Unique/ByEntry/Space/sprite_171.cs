
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FoldSystem : AbilitySystem
    {
        internal FoldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 把一小片空间折起来：地面真的被折出一道褶
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.85f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);

            // 折缝张开时把人往褶外弹，站不住脚
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hasTarget ? 1.8f : 1.1f);

            if (hasTarget)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            else
            {
                // 没人在褶里，折起来的地面反震自己：内耳失衡
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.8f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
