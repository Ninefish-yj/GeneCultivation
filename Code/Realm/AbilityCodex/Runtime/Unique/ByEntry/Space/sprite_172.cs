// ============================================================
// 文件: sprite_172.cs
// 职责: 172 瞬步：被动似被星光映过；每一步跨过一小段空间，掠过处只留一线刀风。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>172 瞬步：被动似被星光映过；每一步跨过一小段空间，掠过处只留一线刀风。</summary>
    internal sealed class S172System : AbilitySystem
    {
        internal S172System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 被跳过的空间滞后
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 百步一瞬，第二段踏空再斩
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 脚下再无实地，平衡全失
        }
    }
}
