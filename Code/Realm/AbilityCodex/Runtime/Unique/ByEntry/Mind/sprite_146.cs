// ============================================================
// 文件: sprite_146.cs
// 职责: 146 定身术：以纯粹意志按住身体，连呼吸心跳都变慢；三段施法者也近乎凝固。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>146 定身术：以纯粹意志按住身体，连呼吸心跳都变慢；三段施法者也近乎凝固。</summary>
    internal sealed class S146System : AbilitySystem
    {
        internal S146System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 3f + pCtx.Stage); // 意志压住身体
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f); // 连时间感都凝固
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 一方时空为之停滞
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2.5f); // 自己也近乎凝固
            }
        }
    }
}
