// ============================================================
// 文件: sprite_241.cs
// 职责: 241 种子库：先埋种作记，再催生时种子反哺；三段种子在体内生根。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>241 种子库：先埋种作记，再催生时种子反哺；三段种子在体内生根。</summary>
    internal sealed class S241System : AbilitySystem
    {
        internal S241System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：先把种子埋进目标体内
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 种壳护身
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                        AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：种子萌发反哺
                if (pCtx.Stage >= 3)
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 种子在体内生根
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }
}
