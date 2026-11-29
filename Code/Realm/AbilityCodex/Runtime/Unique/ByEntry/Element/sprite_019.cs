// ============================================================
// 文件: sprite_019.cs
// 职责: 019 虹吸：在两点之间架起压力差，把一侧的生命抽向另一侧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>019 虹吸：在两点之间架起压力差，把一侧的生命抽向另一侧。</summary>
    internal sealed class S019System : AbilitySystem
    {
        internal S019System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.03f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f); // 抽到另一侧
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f * pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 压力差两端被连起
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 心神被逆流冲刷
        }
    }
}
