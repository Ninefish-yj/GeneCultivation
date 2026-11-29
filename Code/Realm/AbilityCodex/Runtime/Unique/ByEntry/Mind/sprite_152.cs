// ============================================================
// 文件: sprite_152.cs
// 职责: 152 失忆术：抹去一整段重要记忆造成认知缺口；三段施法者的身份也随之淡化。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>152 失忆术：抹去一整段重要记忆造成认知缺口；三段施法者的身份也随之淡化。</summary>
    internal sealed class S152System : AbilitySystem
    {
        internal S152System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.2f); // 认知缺口令战力流失
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 记忆被撕开的刺痛
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f); // 连身份一并抹去
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己的身份也淡了
        }
    }
}
