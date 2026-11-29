// ============================================================
// 文件: sprite_122.cs
// 职责: 122 群盲：抹去一域视觉，黑暗中集体失神；三段时自身也目不能视。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>122 群盲：抹去一域视觉，黑暗中集体失神；三段时自身也目不能视。</summary>
    internal sealed class S122System : AbilitySystem
    {
        internal S122System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 施术者熟悉黑暗
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也目不能视
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
        }
    }
}
