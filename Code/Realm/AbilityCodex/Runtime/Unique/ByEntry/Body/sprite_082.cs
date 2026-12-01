
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>铁血：血浓如浆，破口处即刻凝痂；血太稠，四肢发麻、动作变慢。</summary>
    internal sealed class SanguineIronSystem : AbilitySystem
    {
        internal SanguineIronSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float hpRatio = pCtx.Caster.getHealthRatio();
            float missing = 1f - hpRatio;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            float heal = pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.15f + pCtx.Stage * 0.02f);
            // 失血过多时血都凝不住痂（血量分支，非 Stage）
            if (hpRatio < 0.35f) heal *= 0.6f;

            AbilityKit.SelfHeal(pCtx.Caster, heal);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.8f);

            // 凝血时溢出的血气，近旁同族也跟着收口
            if (missing > 0.5f)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.88f, 0f);
        }
    }
}
