// ============================================================
// 文件: sprite_189.cs
// 职责: 189 空间切割：被动直觉灵敏；撕开一道裂缝，窄域吞噬一切，并留下余裂。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>189 空间切割：被动直觉灵敏；撕开一道裂缝，窄域吞噬一切，并留下余裂。</summary>
    internal sealed class S189System : AbilitySystem
    {
        internal S189System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.45f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f), 2.5f + pCtx.Stage, 0.8f); // 未闭合的余裂
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 裂痕蔓延，伤口难合
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身跌在裂缝边缘
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }
}
