
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LavaFieldSystem : AbilitySystem
    {
        internal LavaFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 从地底引出一条灼热熔流，只顺着地势向下淌。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage * 0.5f);

            // 岩浆向前涌，逼得敌人连连后退
            int fled = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.5f);
            if (fled > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "weakened", 2f);

            // 体内随之升温，用后数小时高烧不退
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
