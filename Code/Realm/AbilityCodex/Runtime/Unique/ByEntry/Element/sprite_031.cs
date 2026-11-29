// ============================================================
// 文件: sprite_031.cs
// 职责: 031 寂灭寒潮：让一片区域的温度逼近绝对零度，分子与行动一并停滞。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>031 寂灭寒潮：让一片区域的温度逼近绝对零度，分子与行动一并停滞。</summary>
    internal sealed class S031System : AbilitySystem
    {
        internal S031System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 3f); // 代谢几近停止，形如假死
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f); // 万物冻止
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
