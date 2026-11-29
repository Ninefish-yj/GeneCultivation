// ============================================================
// 文件: sprite_231.cs
// 职责: 231 岁月永恒：把自身锚定在不变的一刻，不老不死，代价是永不变化。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>231 岁月永恒：把自身锚定在不变的一刻，不老不死，代价是永不变化。</summary>
    internal sealed class S231System : AbilitySystem
    {
        internal S231System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f); // 锚定外溢，身边时间被钉住
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 如化石般静止，难以前进
        }
    }
}
