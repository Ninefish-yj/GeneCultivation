// ============================================================
// 文件: sprite_249.cs
// 职责: 249 荆棘甲：藤甲披身反弹近身者，三段连自己也被尖刺缚住。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>249 荆棘甲：藤甲披身反弹近身者，三段连自己也被尖刺缚住。</summary>
    internal sealed class S249System : AbilitySystem
    {
        internal S249System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.03f)); // 尖刺反伤
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 二段：万刺森然
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 此身即荆棘堡，寸步难行
        }
    }
}
