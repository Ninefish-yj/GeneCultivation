// ============================================================
// 文件: sprite_379.cs
// 职责: 379 豁免：对一种概念伤害免疫，免疫越广感知越麻木。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>379 豁免：对一种概念伤害免疫，免疫越广感知越麻木。</summary>
    internal sealed class S379System : AbilitySystem
    {
        internal S379System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 失去对万物的感知
        }
    }
}
