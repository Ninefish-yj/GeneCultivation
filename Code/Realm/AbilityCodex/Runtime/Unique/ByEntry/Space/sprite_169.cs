// ============================================================
// 文件: sprite_169.cs
// 职责: 169 穿墙：被动直觉灵敏；化实体为虚影穿过固体，墙隙余震磨伤贴身之敌。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>169 穿墙：被动直觉灵敏；化实体为虚影穿过固体，墙隙余震磨伤贴身之敌。</summary>
    internal sealed class S169System : AbilitySystem
    {
        internal S169System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f); // 墙体内残留的虚化夹层
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 无物可阻，墙体崩口
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 实体难固，形同虚影
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 墙隙碎屑磨伤
        }
    }
}
