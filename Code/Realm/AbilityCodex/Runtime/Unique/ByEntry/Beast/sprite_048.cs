// ============================================================
// 文件: sprite_048.cs
// 职责: 048 蝉鸣：高频声只在目标耳中响起，先乱平衡再削韧性。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>048 蝉鸣：高频声只在目标耳中响起，先乱平衡再削韧性。</summary>
    internal sealed class S048System : AbilitySystem
    {
        internal S048System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f); // 听觉被夺
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage); // 失衡跌倒
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 共振伤及内耳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 鼓膜被震穿，世界从此嗡鸣
        }
    }
}
