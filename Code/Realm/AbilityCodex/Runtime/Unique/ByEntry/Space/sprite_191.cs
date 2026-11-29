// ============================================================
// 文件: sprite_191.cs
// 职责: 191 归位：被动直觉灵敏；把旧标记变成归处，折返途中身形虚化并稳住伤势。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>191 归位：被动直觉灵敏；把旧标记变成归处，折返途中身形虚化并稳住伤势。</summary>
    internal sealed class S191System : AbilitySystem
    {
        internal S191System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f), "slowness", 2.5f); // 折返撕开的空痕
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 沿途留下新的归位点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 总被拉回原点，难以远离
        }
    }
}
