// ============================================================
// 文件: sprite_142.cs
// 职责: 142 镇定：心如止水，精神干扰被挡在体外并以气血温养；三段后情感尽失，形如木石。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>142 镇定：心如止水，精神干扰被挡在体外并以气血温养；三段后情感尽失，形如木石。</summary>
    internal sealed class S142System : AbilitySystem
    {
        internal S142System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f); // 情绪不起，精神入侵被挡
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f); // 万念不侵，攻击自然落空
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 失去一切情感波动
        }
    }
}
