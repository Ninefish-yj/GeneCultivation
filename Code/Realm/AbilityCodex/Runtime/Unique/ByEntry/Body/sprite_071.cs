// ============================================================
// 文件: sprite_071.cs
// 职责: 071 神经加速：反应快到看清来箭，二段在闪避中反过来记住对手，三段脑过载。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>071 神经加速：反应快到看清来箭，二段在闪避中反过来记住对手，三段脑过载。</summary>
    internal sealed class S071System : AbilitySystem
    {
        internal S071System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2 && pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target); // 看清出招，反向记下这个人
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "slowness", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 念头太快，思维混乱难收
        }
    }
}
