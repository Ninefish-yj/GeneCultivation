
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StaticFieldSystem : AbilitySystem
    {
        internal StaticFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 静电场：铺开后用静电斥力轻推靠近者
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 2.8f + pCtx.Stage * 0.5f, 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (Random.value < 0.4f)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.6f);
        }
    }
}
