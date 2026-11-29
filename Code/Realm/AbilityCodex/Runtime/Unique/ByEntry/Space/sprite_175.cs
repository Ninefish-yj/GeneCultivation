// ============================================================
// 文件: sprite_175.cs
// 职责: 175 夹层：被动直觉灵敏；藏身空间夹层，外界碰不到，出层时蓄势而发。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>175 夹层：被动直觉灵敏；藏身空间夹层，外界碰不到，出层时蓄势而发。</summary>
    internal sealed class S175System : AbilitySystem
    {
        internal S175System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f); // 出层前的一次蓄势
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 在夹层中喘息
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 独立于世，难以重回现实
        }
    }
}
