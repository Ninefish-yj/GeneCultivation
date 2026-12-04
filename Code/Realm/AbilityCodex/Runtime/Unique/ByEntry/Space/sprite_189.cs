
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SpaceRiftSystem : AbilitySystem
    {
        internal SpaceRiftSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 4.8f);
            float fieldRadius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.1f, 3.6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 撕开一道缝：缝会持续吞噬靠近的东西
            AbilityKit.SpawnField(pCtx, fieldRadius, 2.5f + pCtx.Stage, 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.42f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);

            // 缝合拢时的拉扯把人往两侧甩开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hasTarget ? 2.2f : 1.2f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);

            // 撕空间反噬：整条胳膊发麻
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float fieldRadius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.1f, 3.6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, fieldRadius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            // 活物靠近会被裂缝拽住
            AbilityKit.AreaStatus(pCtx.Caster, anchor, fieldRadius, "slowness", 1.2f);
        }
    }
}
