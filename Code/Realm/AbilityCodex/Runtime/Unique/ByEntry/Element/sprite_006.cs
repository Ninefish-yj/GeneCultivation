// ============================================================
// 文件: sprite_006.cs
// 职责: 006 风化：把岁月压缩进一片区域，钢铁生锈、岩石粉化。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>006 风化：把岁月压缩进一片区域，钢铁生锈、岩石粉化。</summary>
    internal sealed class S006System : AbilitySystem
    {
        internal S006System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 数十年朽坏压于一瞬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 岁月反噬，皮肉悄悄衰老
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.04f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 风化剥蚀
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f);
        }
    }
}
