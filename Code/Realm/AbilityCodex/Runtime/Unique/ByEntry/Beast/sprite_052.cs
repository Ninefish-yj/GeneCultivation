// ============================================================
// 文件: sprite_052.cs
// 职责: 052 猫九命：回血、护盾、闪避齐上；三段九命将尽。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>052 猫九命：回血、护盾、闪避齐上；三段九命将尽。</summary>
    internal sealed class CatNineLivesSystem : AbilitySystem
    {
        internal CatNineLivesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
