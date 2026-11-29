// ============================================================
// 文件: sprite_211.cs
// 职责: 211 光阴刃：把时间压成窄刃，斩中者瞬间衰老，刃上残岁反哺自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>211 光阴刃：把时间压成窄刃，斩中者瞬间衰老，刃上残岁反哺自身。</summary>
    internal sealed class S211System : AbilitySystem
    {
        internal S211System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.09f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.2f); // 一斩白发
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f)); // 刃上残岁入己身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "poisoned", 2.5f); // 断口被岁月腐蚀
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的岁月也被刃削短
        }
    }
}
