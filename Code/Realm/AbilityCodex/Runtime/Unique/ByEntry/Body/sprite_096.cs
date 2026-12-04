using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>大地震：力灌大地，方圆数里地动山摇；反噬之力把自己的骨头先震裂。</summary>
    internal sealed class GreatQuakeSystem : AbilitySystem
    {
        internal GreatQuakeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 9f);

            // 地形改写：地面真的塌裂，逃的人会踩空
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center,
                AbilityKit.ElementOf(pCtx.Entry.Series), 1f);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.6f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.7f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f + pCtx.Stage);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.02f + pCtx.Stage * 0.008f));
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
