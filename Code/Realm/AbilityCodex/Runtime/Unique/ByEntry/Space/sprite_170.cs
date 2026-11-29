// ============================================================
// 文件: sprite_170.cs
// 职责: 170 障壁：被动诸邪近身稍缓；立起无形力场壁护体，壁面把来敌压滞在外。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>170 障壁：被动诸邪近身稍缓；立起无形力场壁护体，壁面把来敌压滞在外。</summary>
    internal sealed class S170System : AbilitySystem
    {
        internal S170System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 壁愈厚，气机回流
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 困在壁内，难以出击
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f); // 壁体自持
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }
}
