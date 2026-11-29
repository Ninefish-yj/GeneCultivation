// ============================================================
// 文件: sprite_332.cs
// 职责: 332 钢铁之躯：整体金属化，硬得刀枪不入，也硬得难以转身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>332 钢铁之躯：整体金属化，硬得刀枪不入，也硬得难以转身。</summary>
    internal sealed class S332System : AbilitySystem
    {
        internal S332System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f); // 力量暴涨
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 僵硬如铁
        }
    }
}
