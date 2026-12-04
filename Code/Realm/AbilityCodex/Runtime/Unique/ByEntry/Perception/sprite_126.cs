
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HeavenAndEarthEarsSystem : AbilitySystem
    {
        internal HeavenAndEarthEarsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 9f);

            // 感知铺到天地之间：脚下的地先被"认"成了自己的耳目。
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.9f);

            // 被天地盯着的人，脚步会不自觉地慢下来。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);

            // 感知越广，回归时越虚脱——撑不住的时候只能先护住自己。
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
