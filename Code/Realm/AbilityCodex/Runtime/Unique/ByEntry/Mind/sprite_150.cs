// ============================================================
// 文件: sprite_150.cs
// 职责: 150 狂热：灌输向死而战的信念，敌人不顾防御；施法者被狂热催动，三段不见退路。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>150 狂热：灌输向死而战的信念，敌人不顾防御；施法者被狂热催动，三段不见退路。</summary>
    internal sealed class S150System : AbilitySystem
    {
        internal S150System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage * 1.5f); // 信念烧旺自身
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 百折不回，身法更飘
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 被灌输者只顾猛攻
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 向死而战
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 被狂热吞噬，不见退路
        }
    }
}
