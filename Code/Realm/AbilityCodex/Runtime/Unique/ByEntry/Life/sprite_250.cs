// ============================================================
// 文件: sprite_250.cs
// 职责: 250 种子爆裂：先埋种作记，再引爆时藤蔓撕裂；三段体内也埋下爆裂隐患。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>250 种子爆裂：先埋种作记，再引爆时藤蔓撕裂；三段体内也埋下爆裂隐患。</summary>
    internal sealed class S250System : AbilitySystem
    {
        internal S250System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：种子先留在体内
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 落种时先撕开一道口
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                if (pCtx.Stage >= 3)
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 自己体内也种下隐患
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 二段：藤蔓撕裂后缠住
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 体内万种时有爆裂
        }
    }
}
