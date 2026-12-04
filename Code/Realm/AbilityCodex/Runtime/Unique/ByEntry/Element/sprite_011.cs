
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BoilingPointSystem : AbilitySystem
    {
        internal BoilingPointSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 越烫的液体他越拿手，但要贴手才真正沸腾：隔着距离只能蒸出一片白雾。
            float dist = Vector2.Distance(pCtx.Caster.current_position, pCtx.Center);
            bool scald = dist < 2.2f;

            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.6f, 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (scald ? 0.28f : 0.16f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            // 骤然沸腾的汽爆把贴脸的人顶开、烫懵
            if (scald)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 1f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.1f);
            }

            // 体温调节中枢被反复灼伤
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.4f);
        }
    }
}
