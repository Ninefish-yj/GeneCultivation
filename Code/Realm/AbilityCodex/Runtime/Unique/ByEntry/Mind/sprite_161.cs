// ============================================================
// 文件: sprite_161.cs
// 职责: 161 真言：封住谎言，言灵落印后每句话都成束缚；三段施法者自己也不得妄言。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>161 真言：封住谎言，言灵落印后每句话都成束缚；三段施法者自己也不得妄言。</summary>
    internal sealed class S161System : AbilitySystem
    {
        internal S161System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f + pCtx.Stage * 0.8f); // 谎言被封在喉间
            AbilityKit.Mark(pCtx, pCtx.Target); // 言灵落印
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 妄言之痛
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 句句负责，心神被缚
        }
    }
}
