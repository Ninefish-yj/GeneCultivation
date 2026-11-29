// ============================================================
// 文件: sprite_310.cs
// 职责: 310 报应：以盾承伤，再把承受的部分原样返还。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>310 报应：以盾承伤，再把承受的部分原样返还。</summary>
    internal sealed class S310System : AbilitySystem
    {
        internal S310System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 返还的痛也落在自己身上
        }
    }
}
