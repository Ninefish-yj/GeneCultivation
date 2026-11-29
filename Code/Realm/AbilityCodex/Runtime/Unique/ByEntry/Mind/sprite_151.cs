// ============================================================
// 文件: sprite_151.cs
// 职责: 151 心灵链接：先结链共享感知，再让共感的痛楚与念头双向传导；三段自我被群心淹没。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>151 心灵链接：先结链共享感知，再让共感的痛楚与念头双向传导；三段自我被群心淹没。</summary>
    internal sealed class S151System : AbilitySystem
    {
        internal S151System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!linked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先建立链接
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 共享的念头回流
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 链接成形，心防加厚
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f)); // 共感的痛楚反向传导
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f)); // 意念回流为愈
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 感知被占满，反应变慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 心被群心淹没
        }
    }
}
