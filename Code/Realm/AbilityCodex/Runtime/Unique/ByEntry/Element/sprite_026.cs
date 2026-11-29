// ============================================================
// 文件: sprite_026.cs
// 职责: 026 引燃：隔空点燃目标身上已有的火种，以彼之火还施彼身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>026 引燃：隔空点燃目标身上已有的火种，以彼之火还施彼身。</summary>
    internal sealed class S026System : AbilitySystem
    {
        internal S026System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool kindled = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            if (!kindled)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先找到可点的火种
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f + pCtx.Stage);
                return;
            }
            if (pCtx.Stage >= 2) // 火势借风蔓延，先把邻火点亮
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.6f, 1.2f, 9f), "burning", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 自身沦为火的宿主
        }
    }
}
