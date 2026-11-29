// ============================================================
// 文件: sprite_037.cs
// 职责: 037 蛛丝：腕间抽丝黏住猎物，越挣扎越慢，丝线同时抽走气血。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>037 蛛丝：腕间抽丝黏住猎物，越挣扎越慢，丝线同时抽走气血。</summary>
    internal sealed class S037System : AbilitySystem
    {
        internal S037System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool bound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (!bound)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 第一段只是把丝黏上去
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage); // 千丝收束
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f);
            AbilityKit.SelfHeal(pCtx.Caster, damage * 0.09f); // 抽其气血回身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自身也被丝线缠绕，行动滞涩
        }
    }
}
