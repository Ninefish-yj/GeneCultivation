// ============================================================
// 文件: sprite_068.cs
// 职责: 068 轻身：失重踏风，自身闪避并拖慢周围；三段难落回地面。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>068 轻身：失重踏风，自身闪避并拖慢周围；三段难落回地面。</summary>
    internal sealed class LightBodySystem : AbilitySystem
    {
        internal LightBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f);
        }
    }
}
