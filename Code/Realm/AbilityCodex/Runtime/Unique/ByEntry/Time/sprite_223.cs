
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EternalInstantSystem : AbilitySystem
    {
        internal EternalInstantSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            // 一瞬内完成无数次攻击：范围伤害 + 把敌人推开
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.7f, 1.2f + pCtx.Stage * 0.3f);
            // 非阶段差异：主观时间拉得越长，燃尽越重，先补一口
            if (pCtx.Caster.getHealthRatio() < 0.4f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
