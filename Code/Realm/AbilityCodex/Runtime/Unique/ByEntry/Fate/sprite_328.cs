// ============================================================
// 文件: sprite_328.cs
// 职责: 328 命运之秤：称量双方命数，重者胜、轻者受创。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>328 命运之秤：称量双方命数，重者胜、轻者受创。</summary>
    internal sealed class S328System : AbilitySystem
    {
        internal S328System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 0.5f;
            if (mine + 0.05f * pCtx.Stage >= theirs)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己被称轻
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
        }
    }
}
