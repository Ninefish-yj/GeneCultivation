// ============================================================
// 文件: sprite_015.cs
// 职责: 015 瘴气：从自身呼出缓慢扩散的毒雾，吸入者逐渐虚弱，雾随呼吸扩张。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>015 瘴气：从自身呼出缓慢扩散的毒雾，吸入者逐渐虚弱，雾随呼吸扩张。</summary>
    internal sealed class S015System : AbilitySystem
    {
        internal S015System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 自身的肺先被蚀坏
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 毒雾蚀身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f); // 成片虚弱
        }
    }
}
