
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DomainExpansionSystem : AbilitySystem
    {
        internal DomainExpansionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 领域里的空间归他管：铺开的瞬间边界炸开一圈冲击
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.5f, 1f, true);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);

            if (hasTarget)
            {
                // 展开的瞬间把圈里的人顶到领域边缘
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }
            else
            {
                // 空场展开：白占一块地，精神消耗压在自己身上
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
