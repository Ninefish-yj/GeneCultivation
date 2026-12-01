using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ProvocationSystem : AbilitySystem
    {
        internal ProvocationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            // 二次点燃：先骂一句，再骂一句，火就压不住了
            bool rekindle = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "rage", 3f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            // 点着别人的火，自己心里也烧起来
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);

            if (!rekindle)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            // 怒极的人一头撞上来，被气浪震开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 1.6f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            // 火势压不住时，整片都被烧穿
            if (pCtx.Stage >= 3)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
        }
    }
}
