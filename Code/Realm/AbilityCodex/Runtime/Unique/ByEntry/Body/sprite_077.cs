
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>血怒：伤越重眼越亮，痛觉被怒火盖住；怒火退时旧伤一起发作。</summary>
    internal sealed class BloodRageSystem : AbilitySystem
    {
        internal BloodRageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            AbilityKit.SelfStatus(pCtx.Caster, "rage",
                Mathf.Clamp(3f + missing * 4f + pCtx.Stage * 0.5f, 3f, 9f));

            // 血够多的时候只是憋着，血放出去了才会扑上去（血量分支，非 Stage）
            if (missing >= 0.5f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f + pCtx.Stage * 0.3f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.90f, 0.10f);
        }
    }
}
