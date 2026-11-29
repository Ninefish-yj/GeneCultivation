// ============================================================
// 文件: sprite_227.cs
// 职责: 227 时间之眼：一眼看穿过去未来，先标出命门，再在命门上收束。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>227 时间之眼：一眼看穿过去未来，先标出命门，再在命门上收束。</summary>
    internal sealed class S227System : AbilitySystem
    {
        internal S227System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool exposed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!exposed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 命门被标出
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 一眼看到生路
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 先避开未来的反击
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.4f + pCtx.Stage * 0.5f); // 命门被点
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 看破时间的虚无
        }
    }
}
