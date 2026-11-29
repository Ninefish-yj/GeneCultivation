// ============================================================
// 文件: sprite_057.cs
// 职责: 057 蜕皮：褪去旧皮，连伤带咒一并甩在地上。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>057 蜕皮：褪去旧皮，连伤带咒一并甩在地上。</summary>
    internal sealed class S057System : AbilitySystem
    {
        internal S057System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + pCtx.Stage * 0.02f)); // 旧躯尽褪
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 旧壳留在原地迷惑对手
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 新皮更韧
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每蜕一次皮，记忆薄一层
        }
    }
}
