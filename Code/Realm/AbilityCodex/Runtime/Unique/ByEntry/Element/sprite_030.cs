
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SkyMeltdownSystem : AbilitySystem
    {
        internal SkyMeltdownSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 云层烧成赤红，火点坠落的范围随他自身的烧灼程度扩大：
            // 天火的反噬也在他身上，越是被烧得狠，天火落得越广。
            float scorch = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + scorch * 0.4f + pCtx.Stage * 0.05f), 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.SpawnField(pCtx, radius, 5f, 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.10f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            // 火点砸地，人被震开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }
}
