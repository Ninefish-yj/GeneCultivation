using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ElephantTreadSystem : AbilitySystem
    {
        internal ElephantTreadSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.1f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            // 一脚下去，站不稳的全被掀翻
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.4f + pCtx.Stage * 0.2f);
            // 地面被跺裂，脚下再没有能借力的地方
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.7f);

            // 已经被震趴下的人再吃一次塌陷
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 1f;
            if (targetHp < 0.5f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f, damage * 0.08f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "weakened", 2f);

            // 震动顺着骨头反噬自己
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }
    }
}
