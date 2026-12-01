
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>千钧力：托起千斤石梁，也把敌人整条抓起来扔出去；用完全身肌肉纤维透支。</summary>
    internal sealed class MyriadMightSystem : AbilitySystem
    {
        internal MyriadMightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 力竭反而豁得出去，这一下抡得更狠（血量分支，非 Stage）
            bool spent = pCtx.Caster.getHealthRatio() < 0.5f;
            float mult = (spent ? 0.30f : 0.22f) + pCtx.Stage * 0.06f;

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * mult);

            if (pCtx.Target != null)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Target.current_position, 1.8f, 3.2f + pCtx.Stage * 0.4f);
            else
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);

            if (spent)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.5f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
