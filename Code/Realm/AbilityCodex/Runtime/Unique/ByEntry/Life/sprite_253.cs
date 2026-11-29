// ============================================================
// 文件: sprite_253.cs
// 职责: 253 菌毯：菌丝铺网先削弱再束缚；三段施法者被菌毯同化。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>253 菌毯：菌丝铺网先削弱再束缚；三段施法者被菌毯同化。</summary>
    internal sealed class S253System : AbilitySystem
    {
        internal S253System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 二段：感知到就束缚
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 8f); // 被菌毯同化，渐失人形
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 2f); // 菌毯持续同化施法者
        }
    }
}
