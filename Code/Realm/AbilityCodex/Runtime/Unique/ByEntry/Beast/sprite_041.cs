// ============================================================
// 文件: sprite_041.cs
// 职责: 041 犬嗅：贴地嗅出数日前的气味，标记之后直取破绽。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>041 犬嗅：贴地嗅出数日前的气味，标记之后直取破绽。</summary>
    internal sealed class S041System : AbilitySystem
    {
        internal S041System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool tracked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            if (!tracked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先留下气味线索
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.04f)); // 循味直咬破绽
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 万千气味同时涌来，辨不清方向
        }
    }
}
