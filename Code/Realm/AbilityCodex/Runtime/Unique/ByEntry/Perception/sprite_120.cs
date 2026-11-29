// ============================================================
// 文件: sprite_120.cs
// 职责: 120 听雨：从雨声里分辨极远动静，被察觉者脚步迟滞。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>120 听雨：从雨声里分辨极远动静，被察觉者脚步迟滞。</summary>
    internal sealed class S120System : AbilitySystem
    {
        internal S120System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); // 雨声先至，身先避
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 雨声不止，身心俱疲
        }
    }
}
