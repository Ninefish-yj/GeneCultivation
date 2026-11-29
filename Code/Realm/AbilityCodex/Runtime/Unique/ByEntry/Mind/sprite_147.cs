// ============================================================
// 文件: sprite_147.cs
// 职责: 147 忿怒引：扬声挑衅把敌意全揽上身，替队友挡火力；三段时伤遍体。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>147 忿怒引：扬声挑衅把敌意全揽上身，替队友挡火力；三段时伤遍体。</summary>
    internal sealed class S147System : AbilitySystem
    {
        internal S147System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 挑衅激起自身战意
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 绷紧身心准备挨打
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 敌人气势被压住
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 万矢归身，敌人被牵住脚步
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 承受所有攻击
        }
    }
}
