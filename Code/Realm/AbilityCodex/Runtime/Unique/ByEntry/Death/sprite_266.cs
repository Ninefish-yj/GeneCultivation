// ============================================================
// 文件: sprite_266.cs
// 职责: 266 阴影：入影则难以察觉，三段索性舍弃实体换取极致隐匿。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>266 阴影：入影则难以察觉，三段索性舍弃实体换取极致隐匿。</summary>
    internal sealed class S266System : AbilitySystem
    {
        internal S266System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(2.5f, pCtx.Entry.Duration);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), 3f, 1f); // 影间瞬移的落点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 失去实体，攻击随之虚弱
        }
    }
}
