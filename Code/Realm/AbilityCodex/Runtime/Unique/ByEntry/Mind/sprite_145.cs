// ============================================================
// 文件: sprite_145.cs
// 职责: 145 心智护壁：脑中筑墙抵御精神入侵，侵入者被记印后原路弹回；三段与外界情感隔绝。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>145 心智护壁：脑中筑墙抵御精神入侵，侵入者被记印后原路弹回；三段与外界情感隔绝。</summary>
    internal sealed class S145System : AbilitySystem
    {
        internal S145System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f); // 护壁越段位越厚
            AbilityKit.Mark(pCtx, pCtx.Target); // 记下侵入者
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "stunned", 1.2f); // 精神攻击原路弹回
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 与外界情感隔绝
        }
    }
}
