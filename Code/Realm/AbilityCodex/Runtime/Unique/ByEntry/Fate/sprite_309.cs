// ============================================================
// 文件: sprite_309.cs
// 职责: 309 命运之骰：一击强弱由骰点决定，段位提高骰面下限。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>309 命运之骰：一击强弱由骰点决定，段位提高骰面下限。</summary>
    internal sealed class S309System : AbilitySystem
    {
        internal S309System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            int roll = Random.Range(1, 7);
            float scale = (0.8f + roll * 0.22f) * (0.7f + pCtx.Stage * 0.15f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.8f + roll * 0.05f), 1.2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f * scale);
            if (roll >= 5) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3 && roll == 1)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 骰运不佳
        }
    }
}
