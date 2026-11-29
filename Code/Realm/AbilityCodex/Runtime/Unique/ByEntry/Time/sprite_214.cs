// ============================================================
// 文件: sprite_214.cs
// 职责: 214 预见未来：先标出未来线，收束之刻在更远处引爆。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>214 预见未来：先标出未来线，收束之刻在更远处引爆。</summary>
    internal sealed class S214System : AbilitySystem
    {
        internal S214System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool confirmed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 看到攻击线先让开
            if (!confirmed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage); // 未来线尚未收束
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.2f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.06f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "stunned", 1.5f);
            }
            if (pCtx.Stage >= 2 && confirmed)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 被改写未来后的虚脱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 知见未来，当下失去期待
        }
    }
}
