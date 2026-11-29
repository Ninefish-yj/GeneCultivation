// ============================================================
// 文件: sprite_210.cs
// 职责: 210 错时：动作与当下错开，攻击只能穿过残影，错位只维持数息。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>210 错时：动作与当下错开，攻击只能穿过残影，错位只维持数息。</summary>
    internal sealed class S210System : AbilitySystem
    {
        internal S210System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f); // 敌人抓的是残影
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 错位锚点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3.5f); // 难以回到当下
        }
    }
}
