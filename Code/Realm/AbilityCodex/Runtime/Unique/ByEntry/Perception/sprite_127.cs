// ============================================================
// 文件: sprite_127.cs
// 职责: 127 绝对洞察：穿透表象直达本质，被看破者再无藏身之处。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>127 绝对洞察：穿透表象直达本质，被看破者再无藏身之处。</summary>
    internal sealed class S127System : AbilitySystem
    {
        internal S127System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身再无秘密，无处藏身
        }
    }
}
