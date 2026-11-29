// ============================================================
// 文件: sprite_195.cs
// 职责: 195 虚位：被动似被星光映过；把来袭落点移到别处，代价是自身出手也常打偏。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>195 虚位：被动似被星光映过；把来袭落点移到别处，代价是自身出手也常打偏。</summary>
    internal sealed class S195System : AbilitySystem
    {
        internal S195System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 万击皆虚，伤势自稳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 一切落点偏移，自身攻击也常落空
        }
    }
}
