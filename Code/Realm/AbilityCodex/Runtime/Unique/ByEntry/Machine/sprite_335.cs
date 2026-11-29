// ============================================================
// 文件: sprite_335.cs
// 职责: 335 能量护盾：可调强度的能量屏障，撑得越久能量越空。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>335 能量护盾：可调强度的能量屏障，撑得越久能量越空。</summary>
    internal sealed class S335System : AbilitySystem
    {
        internal S335System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 2f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 能量储备掏空
        }
    }
}
