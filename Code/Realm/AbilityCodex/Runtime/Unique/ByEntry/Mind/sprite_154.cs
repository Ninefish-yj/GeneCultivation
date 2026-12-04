using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MassSuggestionSystem : AbilitySystem
    {
        internal MassSuggestionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.4f);
            // 整片人脑中同时响起「后退」，人就真的齐齐后退
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.2f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);
            // 群体植入反噬剧烈
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage * 0.8f);

            if (pCtx.Stage >= 2)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            if (UnityEngine.Random.value < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
        }
    }
}
