
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>巨力：肌肉暴涨，一拳掀翻石碾，气浪把人推出去；代价是身形笨重。</summary>
    internal sealed class GiantStrengthSystem : AbilitySystem
    {
        internal GiantStrengthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);

            AbilityKit.SelfStatus(pCtx.Caster, "rage",
                Mathf.Clamp(3f + missing * 3f + pCtx.Stage * 0.4f, 3f, 9f));

            // 以血换力：气血冲开后回补一点，撑得住这一下
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.06f));

            // 贴脸吃满拳力，隔得远只剩气浪（距离分支，非 Stage）
            bool pointBlank = pCtx.Target != null
                && Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position) <= 2.2f;

            float mult = pointBlank ? 0.24f + pCtx.Stage * 0.05f : 0.15f + pCtx.Stage * 0.04f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * mult);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.2f + pCtx.Stage * 0.4f);

            if (pointBlank)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "stunned", 1f + pCtx.Stage * 0.3f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f + pCtx.Stage);
        }
    }
}
