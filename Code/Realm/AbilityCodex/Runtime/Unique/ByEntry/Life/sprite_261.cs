// ============================================================
// 文件: sprite_261.cs
// 职责: 261 生命之泉：泉眼高频喷涌，域内快速回血；三段泉眼反吸施法者生机。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>261 生命之泉：泉眼高频喷涌，域内快速回血；三段泉眼反吸施法者生机。</summary>
    internal sealed class S261System : AbilitySystem
    {
        internal S261System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.95f + pCtx.Stage * 0.05f), 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5.5f, 0.7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 二段：泉眼也滋养自己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 泉眼反吸，生机外泄
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.2f); // 泉涌催动自身
        }
    }
}
