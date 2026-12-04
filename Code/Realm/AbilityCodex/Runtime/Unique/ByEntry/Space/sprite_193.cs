
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GreatShiftSystem : AbilitySystem
    {
        internal GreatShiftSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);

            // 大挪移不分敌我：整片战场的位置被重新洗过
            int moved = 0;
            try { moved = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S193] scramble " + ex.Message); }

            if (moved > 0)
            {
                // 阵型被拆开：被挪过的单位一时找不着敌人，动作全乱
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            }
            else
            {
                // 周围没人可挪：白费一场，他自己先晕了
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            if (pCtx.Stage >= 3)
            {
                // 挪完整个战场，他自己几乎虚脱
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.8f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }
}
