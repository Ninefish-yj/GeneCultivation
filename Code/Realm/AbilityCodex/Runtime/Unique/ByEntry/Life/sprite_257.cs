// ============================================================
// 文件: sprite_257.cs
// 职责: 257 花海：花海迷敌藏身，施法者借花色持续闪避；三段沉醉花海迷失方向。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>257 花海：花海迷敌藏身，施法者借花色持续闪避；三段沉醉花海迷失方向。</summary>
    internal sealed class S257System : AbilitySystem
    {
        internal S257System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f); // 二段：香色乱神
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 自己也沉醉其中，迷失方向
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f), "slowness", 1.2f);
        }
    }
}
