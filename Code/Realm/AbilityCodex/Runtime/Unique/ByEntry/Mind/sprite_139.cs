// ============================================================
// 文件: sprite_139.cs
// 职责: 139 暗示：先植入一条念头，待印记成熟再下令；二段可下复杂指令，三段施法者自身也活在暗示里。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>139 暗示：先植入一条念头，待印记成熟再下令；二段可下复杂指令，三段施法者自身也活在暗示里。</summary>
    internal sealed class S139System : AbilitySystem
    {
        internal S139System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool seeded = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!seeded)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 只植入念头，指令尚未生效
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f + pCtx.Stage); // 指令落下，身体照做
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 指令越复杂，神志越乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自身身不由己
        }
    }
}
