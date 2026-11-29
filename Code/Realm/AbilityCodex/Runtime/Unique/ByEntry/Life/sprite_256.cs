// ============================================================
// 文件: sprite_256.cs
// 职责: 256 绿意：伤口如植物抽芽般自行长合；三段如植物需光，亏损则衰。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>256 绿意：伤口如植物抽芽般自行长合；三段如植物需光，亏损则衰。</summary>
    internal sealed class S256System : AbilitySystem
    {
        internal S256System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.3f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 0.8f); // 新生的组织更韧
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f); // 二段：绿意向外蔓延
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 离了阳光便衰败
        }
    }
}
