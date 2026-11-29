// ============================================================
// 文件: sprite_184.cs
// 职责: 184 放逐：被动直觉灵敏；先落印，再见印时把目标逐入虚空夹层。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>184 放逐：被动直觉灵敏；先落印，再见印时把目标逐入虚空夹层。</summary>
    internal sealed class S184System : AbilitySystem
    {
        internal S184System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下放逐坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 6f + pCtx.Stage); // 逐入虚空，短暂消失
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 被逐出时的空间拖拽
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 放逐之力反噬，流落虚空
        }
    }
}
