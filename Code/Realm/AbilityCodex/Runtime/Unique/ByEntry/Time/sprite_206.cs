// ============================================================
// 文件: sprite_206.cs
// 职责: 206 岁月痕：先在目标身上刻下旧伤，再次触碰时旧伤尽发。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>206 岁月痕：先在目标身上刻下旧伤，再次触碰时旧伤尽发。</summary>
    internal sealed class S206System : AbilitySystem
    {
        internal S206System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool reopened = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (reopened)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.07f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f); // 裂开的旧伤溃烂
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一层岁月的刻痕
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 皱纹也爬上自己的脸
        }
    }
}
