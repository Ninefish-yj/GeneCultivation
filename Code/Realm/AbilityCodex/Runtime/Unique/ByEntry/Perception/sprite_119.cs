// ============================================================
// 文件: sprite_119.cs
// 职责: 119 感官剥夺：切断一种感官，黑暗与寂静中寸步难行；三段时自身也疏离。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>119 感官剥夺：切断一种感官，黑暗与寂静中寸步难行；三段时自身也疏离。</summary>
    internal sealed class S119System : AbilitySystem
    {
        internal S119System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            string status = AbilityKit.SafeStatus(pCtx.Entry.StatusId);
            if (status == "shield" || status == "rage" || status == "dodge") status = null; // 增益不可施加于敌
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, status ?? "stunned", 2f + pCtx.Stage * 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 自身也渐渐与世疏离，感受淡薄
        }
    }
}
