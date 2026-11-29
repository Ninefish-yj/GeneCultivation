// ============================================================
// 文件: sprite_066.cs
// 职责: 066 兽王降临：一声长啸兽群列阵，领域之内尽受王威压制。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>066 兽王降临：一声长啸兽群列阵，领域之内尽受王威压制。</summary>
    internal sealed class S066System : AbilitySystem
    {
        internal S066System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage, 1.4f); // 兽群列阵
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 兽随从列阵
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f); // 王威震慑
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 万兽听令，自身血性大涨
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f); // 被兽性反噬，人性寸寸消退
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 兽群冲击
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
        }
    }
}
