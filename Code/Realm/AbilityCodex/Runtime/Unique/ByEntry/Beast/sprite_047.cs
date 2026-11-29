// ============================================================
// 文件: sprite_047.cs
// 职责: 047 狼群契约：低吼唤来野狼，围住猎物轮番撕咬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>047 狼群契约：低吼唤来野狼，围住猎物轮番撕咬。</summary>
    internal sealed class S047System : AbilitySystem
    {
        internal S047System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.2f); // 狼群在四周游走合围
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 狼随从围拢
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 血性被狼群点燃
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 渐染狼性，难再与人亲近
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f); // 撕咬留下的创口
        }
    }
}
