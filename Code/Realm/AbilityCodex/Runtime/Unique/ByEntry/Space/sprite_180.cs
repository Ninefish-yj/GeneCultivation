// ============================================================
// 文件: sprite_180.cs
// 职责: 180 错位：被动步履轻快；先落错位印，再引爆时把肢体错开，动作随之扭曲失效。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>180 错位：被动步履轻快；先落错位印，再引爆时把肢体错开，动作随之扭曲失效。</summary>
    internal sealed class S180System : AbilitySystem
    {
        internal S180System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：落印定位
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 四肢错位，步幅散乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身形骸也在错位
        }
    }
}
