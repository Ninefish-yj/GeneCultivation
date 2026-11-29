// ============================================================
// 文件: sprite_182.cs
// 职责: 182 次元壁：被动诸邪近身稍缓；立起次元屏障，持久护体，把来敌压在外侧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>182 次元壁：被动诸邪近身稍缓；立起次元屏障，持久护体，把来敌压在外侧。</summary>
    internal sealed class S182System : AbilitySystem
    {
        internal S182System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 壁内气机自洽
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 与世隔绝，听不见外界
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1.2f); // 贴在壁外的来敌寸步难行
        }
    }
}
