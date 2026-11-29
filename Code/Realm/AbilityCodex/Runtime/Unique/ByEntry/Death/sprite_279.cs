// ============================================================
// 文件: sprite_279.cs
// 职责: 279 冥界之门：地面裂开，靠近者被拖向另一侧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>279 冥界之门：地面裂开，靠近者被拖向另一侧。</summary>
    internal sealed class S279System : AbilitySystem
    {
        internal S279System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 自身也可能被拖入
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
        }
    }
}
