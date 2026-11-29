// ============================================================
// 文件: sprite_174.cs
// 职责: 174 位置交换：被动步履轻快；先与目标互印，二次换位时错开敌阵并借势滑身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>174 位置交换：被动步履轻快；先与目标互印，二次换位时错开敌阵并借势滑身。</summary>
    internal sealed class S174System : AbilitySystem
    {
        internal S174System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下换位坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // v0.59.41：二段才真正换位——此前只挂了减速，"交换"从来没有发生过。
            // 换位失败（目标死亡/落点全是水）时保持原样，不影响下面的余波结算。
            try { AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S174] swap " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 可换多人，阵脚大乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 常被换到险境
        }
    }
}
