// ============================================================
// 文件: sprite_144.cs
// 职责: 144 亢奋：让目标陷入虚妄狂喜、高估自己；喜悦回流施法者，三段连他也被冲昏头。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>144 亢奋：让目标陷入虚妄狂喜、高估自己；喜悦回流施法者，三段连他也被冲昏头。</summary>
    internal sealed class S144System : AbilitySystem
    {
        internal S144System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 高估自己，破绽全露
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f); // 虚妄的喜悦反哺自身
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 直觉过载，回避更快
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 被虚妄喜悦冲昏头
        }
    }
}
