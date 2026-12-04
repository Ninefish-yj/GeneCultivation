
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class UniverseBubbleSystem : AbilitySystem
    {
        internal UniverseBubbleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 造一个微型宇宙：泡里的坐标由他重排
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);

            int scattered = 0;
            if (hasTarget)
            {
                // 泡里只装得下他和对手：位置被小宇宙重新排过
                try { scattered = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S197] bubble " + ex.Message); }
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.7f);
            }
            else
            {
                // 空泡：一切都是白造的，撑泡的心力全砸在自己身上
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
            }

            if (scattered > 0 || hasTarget)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
