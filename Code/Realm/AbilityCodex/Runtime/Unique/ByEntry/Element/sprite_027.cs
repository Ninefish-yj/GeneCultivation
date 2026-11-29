// ============================================================
// 文件: sprite_027.cs
// 职责: 027 雷狱：在指定区域布下雷网，入内者被反复电击，网眼随时间收紧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>027 雷狱：在指定区域布下雷网，入内者被反复电击，网眼随时间收紧。</summary>
    internal sealed class S027System : AbilitySystem
    {
        internal S027System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 0.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 神经被雷烙印，时常痉挛
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f); // 网眼收紧
        }
    }
}
