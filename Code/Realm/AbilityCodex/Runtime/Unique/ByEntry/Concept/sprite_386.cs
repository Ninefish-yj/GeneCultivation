// ============================================================
// 文件: sprite_386.cs
// 职责: 386 概念锚：把自己锚在一个概念上，锚得越牢越难挪动。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>386 概念锚：把自己锚在一个概念上，锚得越牢越难挪动。</summary>
    internal sealed class S386System : AbilitySystem
    {
        internal S386System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 被锚定于一处
        }
    }
}
