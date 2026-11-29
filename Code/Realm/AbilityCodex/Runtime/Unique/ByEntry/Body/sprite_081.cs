// ============================================================
// 文件: sprite_081.cs
// 职责: 081 寸劲：全身之力聚于一点，对已落印的目标隔山打牛，三段蓄力后脱力。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>081 寸劲：全身之力聚于一点，对已落印的目标隔山打牛，三段蓄力后脱力。</summary>
    internal sealed class S081System : AbilitySystem
    {
        internal S081System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.45f, 1.2f, 3f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked) AbilityKit.Mark(pCtx, pCtx.Target); // 暗劲先落在一点
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.34f + pCtx.Stage * 0.08f) * (marked ? 1.8f : 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 蓄力极久，一击之后再无余力
        }
    }
}
