// ============================================================
// 文件: sprite_158.cs
// 职责: 158 心弦：先拨一下探心，再拨到底——心事尽露者当场崩溃；三段施法者的心事也被人窥见。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>158 心弦：先拨一下探心，再拨到底——心事尽露者当场崩溃；三段施法者的心事也被人窥见。</summary>
    internal sealed class S158System : AbilitySystem
    {
        internal S158System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool opened = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!opened)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先拨一下探心
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 心弦被拨，动作发涩
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 心事尽露，斗志瓦解
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f)); // 崩溃痛哭
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 窥心后得到满足
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的心事也藏不住
        }
    }
}
