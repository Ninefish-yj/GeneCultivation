using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>沸血护体：血在皮下烧开，周身一层热浪，近身者先被烫退。</summary>
    internal sealed class BoilingAegisSystem : AbilitySystem
    {
        internal BoilingAegisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);

            // 血快烧干了反而烧得更旺（血量分支，非 Stage）
            float heat = pCtx.Caster.getHealthRatio() < 0.4f ? 1.35f : 1f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * heat, "burning", 2.5f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius * heat, 2.5f + pCtx.Stage * 0.8f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "burning", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.02f + pCtx.Stage * 0.01f));
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.80f, 0.25f);
        }
    }
}
