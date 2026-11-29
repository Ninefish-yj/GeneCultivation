// ============================================================
// 文件: sprite_159.cs
// 职责: 159 思维风暴：在所目标脑中掀起高速思绪风暴，思绪过载者无法思考；三段余波扫及施法者。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>159 思维风暴：在所目标脑中掀起高速思绪风暴，思绪过载者无法思考；三段余波扫及施法者。</summary>
    internal sealed class S159System : AbilitySystem
    {
        internal S159System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage); // 思绪翻涌，出手更快
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.8f); // 脑中翻江倒海
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.05f)); // 思维核心被冲击
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 无法思考，战力下滑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 风暴余波反噬自身
        }
    }
}
