// ============================================================
// 文件: sprite_193.cs
// 职责: 193 大挪移：被动周身错位；一次性把大片范围内的敌我整体换位，打乱战局。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>193 大挪移：被动周身错位；一次性把大片范围内的敌我整体换位，打乱战局。</summary>
    internal sealed class S193System : AbilitySystem
    {
        internal S193System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            // v0.59.41："整体换位"以前只挂状态，谁都没动。这里真的把整片站位重排。
            try { AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S193] scramble " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 换位瞬间失据
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 天地易位，立足不稳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也常被挪到错乱之地
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }
}
