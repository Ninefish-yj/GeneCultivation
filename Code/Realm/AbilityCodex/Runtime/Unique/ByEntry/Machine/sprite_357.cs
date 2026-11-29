// ============================================================
// 文件: sprite_357.cs
// 职责: 357 遥控：以意念远程接管一台机械，接管越远精神越恍惚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>357 遥控：以意念远程接管一台机械，接管越远精神越恍惚。</summary>
    internal sealed class S357System : AbilitySystem
    {
        internal S357System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.8f); // 精神被远程拉扯
        }
    }
}
