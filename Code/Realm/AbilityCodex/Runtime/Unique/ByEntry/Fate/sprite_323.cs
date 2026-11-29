// ============================================================
// 文件: sprite_323.cs
// 职责: 323 因果审判：按目标当前的伤势作出判决，罪重者罚重。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>323 因果审判：按目标当前的伤势作出判决，罪重者罚重。</summary>
    internal sealed class S323System : AbilitySystem
    {
        internal S323System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float guilt = pCtx.Target != null ? 1f - pCtx.Target.getHealthRatio() : 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + guilt * 0.25f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自身也要问心无愧
        }
    }
}
