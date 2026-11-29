// ============================================================
// 文件: sprite_298.cs
// 职责: 298 幸运转轮：一次随机增益，三段赌运反噬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>298 幸运转轮：一次随机增益，三段赌运反噬。</summary>
    internal sealed class FortuneWheelSystem : AbilitySystem
    {
        internal FortuneWheelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            int roll = Random.Range(0, 3);
            string status = roll == 0 ? "rage" : (roll == 1 ? "shield" : "dodge");
            AbilityKit.SelfStatus(pCtx.Caster, status, 3f + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
