// ============================================================
// 文件: sprite_002.cs
// 职责: 002 潮汐牵引：牵引视线内的液体改向，水位守恒——一处涨起必有一处落下。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>002 潮汐牵引：牵引视线内的液体改向，水位守恒——一处涨起必有一处落下。</summary>
    internal sealed class S002System : AbilitySystem
    {
        internal S002System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f); // 潮位立起，回拉才见效
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f + pCtx.Stage * 0.5f); // 借潮势滑步
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 体液随潮枯涨，满月浮肿
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.05f), 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f); // 回拉的水势
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }
}
