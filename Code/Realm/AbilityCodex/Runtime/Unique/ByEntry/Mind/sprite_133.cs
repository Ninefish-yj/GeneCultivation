// ============================================================
// 文件: sprite_133.cs
// 职责: 133 安心：抚平暴怒与恐惧，敌意散尽则战力自溃；自身以血色温养，越伤越补。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>133 安心：抚平暴怒与恐惧，敌意散尽则战力自溃；自身以血色温养，越伤越补。</summary>
    internal sealed class S133System : AbilitySystem
    {
        internal S133System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 情绪被抚平，攻击意志随之瓦解
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.06f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 心绪平和，护体自生
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 再无喜怒哀乐，反应迟钝
        }
    }
}
