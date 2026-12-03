using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SpiderThreadSystem : AbilitySystem
    {
        internal SpiderThreadSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool bound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (!bound)
            {
                // 第一手：丝线黏住目标，为下一刻的收网做记号
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 0.8f + pCtx.Stage * 0.25f);
                return;
            }

            // 收网：丝线沿锁定一路收紧，被缠住的人挣不开
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.4f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f);
            AbilityKit.SelfHeal(pCtx.Caster, damage * 0.08f);

            // 体虚时先结一层茧护住自己
            if (pCtx.Caster.getHealthRatio() < 0.6f)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.4f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }
    }
}
