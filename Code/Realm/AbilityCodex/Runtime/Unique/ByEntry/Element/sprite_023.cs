
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FrostbiteSystem : AbilitySystem
    {
        internal FrostbiteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 以血为引：血珠落在衣襟上，寒霜顺着布料一点点爬满全身。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.12f);
            // 冻伤初起，行动被拖成慢动作
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);

            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            // 血液大量抽离，用后脸色惨白、畏寒
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.4f);
        }
    }
}
