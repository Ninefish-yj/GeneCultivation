// ============================================================
// 文件: sprite_194.cs
// 职责: 194 绝对防御：被动诸邪稍缓；身周结成绝对封闭的空间球，万法难侵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>194 绝对防御：被动诸邪稍缓；身周结成绝对封闭的空间球，万法难侵。</summary>
    internal sealed class S194System : AbilitySystem
    {
        internal S194System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f); // 球壁压滞贴壁之敌
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 球内气息自足
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 困死球内，无法主动出击
            }
        }
    }
}
