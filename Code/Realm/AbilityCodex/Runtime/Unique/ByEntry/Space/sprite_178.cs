// ============================================================
// 文件: sprite_178.cs
// 职责: 178 质点：被动似被星光映过；把自身压缩成一点，极难被命中，代价是行动凝滞。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>178 质点：被动似被星光映过；把自身压缩成一点，极难被命中，代价是行动凝滞。</summary>
    internal sealed class S178System : AbilitySystem
    {
        internal S178System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 点外裹一层压缩壳
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 藏于无形，但起身极慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 压缩过度，难以复原
        }
    }
}
