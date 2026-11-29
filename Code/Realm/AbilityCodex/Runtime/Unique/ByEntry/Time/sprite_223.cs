// ============================================================
// 文件: sprite_223.cs
// 职责: 223 永恒一瞬：把一瞬拉成主观永恒，在其中完成无数次动作。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>223 永恒一瞬：把一瞬拉成主观永恒，在其中完成无数次动作。</summary>
    internal sealed class S223System : AbilitySystem
    {
        internal S223System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 百次出手
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f); // 百次闪身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 外界只过了一瞬
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 永恒里也要喘口气
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 困于永恒，难尝变化
        }
    }
}
