
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class YearsAssaultSystem : AbilitySystem
    {
        internal YearsAssaultSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            // 非阶段差异：对手气血越盛，被压缩的一生落差越大，伤害越重
            bool vigorous = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() > 0.6f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * ((vigorous ? 0.42f : 0.30f) + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.4f);
            if (vigorous)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
