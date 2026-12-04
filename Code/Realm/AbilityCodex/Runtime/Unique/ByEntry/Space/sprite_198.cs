
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HeavenAndEarthReversalSystem : AbilitySystem
    {
        internal HeavenAndEarthReversalSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 上下左右一起翻过来：地形被整个调了个个儿
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 1.2f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);

            // 颠倒的一瞬，人能站的位置全乱了
            int flipped = 0;
            try { flipped = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S198] reversal " + ex.Message); }

            // 脚下"地面"跑到头顶：所有人被甩向新的下方
            if (hasTarget || flipped > 0)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.5f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);

            if (pCtx.Stage >= 3)
            {
                // 逆转整片空间，自己也长时间失去平衡
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }
}
