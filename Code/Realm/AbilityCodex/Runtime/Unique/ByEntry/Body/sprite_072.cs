// ============================================================
// 文件: sprite_072.cs
// 职责: 072 骨刺：骨刃从皮下爆出，既作武器也当甲，三段骨刺离体后关节渐僵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>072 骨刺：骨刃从皮下爆出，既作武器也当甲，三段骨刺离体后关节渐僵。</summary>
    internal sealed class S072System : AbilitySystem
    {
        internal S072System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f + (pCtx.Stage >= 2 ? 0.6f : 0f), 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 骨甲即时包裹全身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 骨骼异化，关节渐僵
        }
    }
}
