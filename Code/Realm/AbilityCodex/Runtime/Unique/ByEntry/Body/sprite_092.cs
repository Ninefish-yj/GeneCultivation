// ============================================================
// 文件: sprite_092.cs
// 职责: 092 无相：身体可随意改形伪装，二段放出残影化身迷惑来敌，三段真身难辨。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>092 无相：身体可随意改形伪装，二段放出残影化身迷惑来敌，三段真身难辨。</summary>
    internal sealed class S092System : AbilitySystem
    {
        internal S092System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f), 2.5f + pCtx.Stage, 1f); // 化身瞬时散开
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "weakened", 2f + pCtx.Stage * 0.5f); // 真假难辨，出手迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 形态过杂，自己也难认本相
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f), "weakened", 0.8f); // 残影不断变换
        }
    }
}
