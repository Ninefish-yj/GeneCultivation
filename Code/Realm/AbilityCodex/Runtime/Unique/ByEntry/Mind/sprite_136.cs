// ============================================================
// 文件: sprite_136.cs
// 职责: 136 怯意：种下"你不行"的念头，敌人未战先怯；施法者借影子隐入暗处，自己也渐失勇气。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>136 怯意：种下"你不行"的念头，敌人未战先怯；施法者借影子隐入暗处，自己也渐失勇气。</summary>
    internal sealed class S136System : AbilitySystem
    {
        internal S136System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 0.6f); // 念头扎根，信心先塌
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage); // 影子比常人浓，顺势隐去
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 未战先怯，脚步发沉
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自己也常怀怯意
        }
    }
}
