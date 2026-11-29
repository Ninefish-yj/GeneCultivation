// ============================================================
// 文件: sprite_035.cs
// 职责: 035 鹰眼：锁定猎物后视野收束成一点，看得越清自身越轻捷。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>035 鹰眼：锁定猎物后视野收束成一点，看得越清自身越轻捷。</summary>
    internal sealed class S035System : AbilitySystem
    {
        internal S035System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 先把猎物刻进眼底
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.6f); // 直觉驱动，先一步侧身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 看穿破绽，守势被削
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 视野只剩一点，周遭全盲需人护持
            }
        }
    }
}
