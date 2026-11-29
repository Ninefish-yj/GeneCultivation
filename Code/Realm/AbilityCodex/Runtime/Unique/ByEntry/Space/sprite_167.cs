// ============================================================
// 文件: sprite_167.cs
// 职责: 167 缩地：被动步履轻快、衣角无风；以风为源缩短两点距离，踏痕自成一域拖滞追兵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>167 缩地：被动步履轻快、衣角无风；以风为源缩短两点距离，踏痕自成一域拖滞追兵。</summary>
    internal sealed class S167System : AbilitySystem
    {
        internal S167System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f); // 未复原的空间褶皱
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 丈地缩为寸，追兵先陷褶皱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 空间压缩反噬骨缝
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f), "slowness", 1f);
        }
    }
}
