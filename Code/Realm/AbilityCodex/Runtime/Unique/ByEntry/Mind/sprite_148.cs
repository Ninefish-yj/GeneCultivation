// ============================================================
// 文件: sprite_148.cs
// 职责: 148 催眠：单调节奏引人浅眠，二段沉入深梦，三段施法者自己也常在半梦半醒之间。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>148 催眠：单调节奏引人浅眠，二段沉入深梦，三段施法者自己也常在半梦半醒之间。</summary>
    internal sealed class S148System : AbilitySystem
    {
        internal S148System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.5f + pCtx.Stage * 1.2f); // 浅眠，失去行动力
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f); // 深梦中连挣扎都迟缓
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自己也醒不透
        }
    }
}
