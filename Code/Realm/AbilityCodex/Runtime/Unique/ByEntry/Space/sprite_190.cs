// ============================================================
// 文件: sprite_190.cs
// 职责: 190 坐标钉：被动步履轻快；先钉下空间坐标，回钉时锁死方位并回补自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>190 坐标钉：被动步履轻快；先钉下空间坐标，回钉时锁死方位并回补自身。</summary>
    internal sealed class S190System : AbilitySystem
    {
        internal S190System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：钉下坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 坐标回补
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 天涯可锁，方位被钉死
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自身也被坐标束缚
        }
    }
}
