// ============================================================
// 文件: sprite_203.cs
// 职责: 203 衰老：抽走目标气力，枯竭化作自身养分，越抽越难自持。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>203 衰老：抽走目标气力，枯竭化作自身养分，越抽越难自持。</summary>
    internal sealed class S203System : AbilitySystem
    {
        internal S203System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.012f)); // 抽来的气力入己身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3.5f); // 枯竭到坏死的程度
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 衰老之力也波及自身
        }
    }
}
