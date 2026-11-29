// ============================================================
// 文件: sprite_338.cs
// 职责: 338 拼装：就地取材拼出机械装置，装置会替施法者持续作战。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>338 拼装：就地取材拼出机械装置，装置会替施法者持续作战。</summary>
    internal sealed class S338System : AbilitySystem
    {
        internal S338System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 被自己拼装的机械缠住
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
