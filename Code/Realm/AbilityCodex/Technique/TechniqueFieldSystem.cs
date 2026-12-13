using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 场域招式的驻留结算：环撑开的那几秒里按节拍续伤、续状态。
    /// 首跳全额由通用结算打，这里只补后续跳，同一次施放不会被算两遍。
    /// 锚点跟随施法者，人走环走，与演出口径一致。
    /// </summary>
    internal sealed class TechniqueFieldSystem : AbilitySystem
    {
        private readonly float _radius;
        private readonly float _tickRatio;
        private readonly string _statusId;
        private readonly float _statusDuration;

        internal TechniqueFieldSystem(AbilityCodexEntry pEntry, TechniqueDef pDef, float pRadius)
            : base(pEntry)
        {
            _radius = Mathf.Max(1.2f, pRadius);
            _tickRatio = 0.22f;
            _statusId = pDef != null ? pDef.StatusId : null;
            _statusDuration = pDef != null
                ? Mathf.Clamp(pDef.StatusDuration * 0.5f, 0.8f, 3f)
                : 1.5f;
        }

        /// <summary>首跳交给 <see cref="AbilityKit.ExecuteDefault"/>，此处留空避免双份伤害。</summary>
        internal override void OnCast(AbilityCastContext pCtx) { }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Vector2 at = AbilityKit.AnchorOf(pCtx);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * _tickRatio;
            AbilityKit.AreaDamage(pCtx.Caster, at, _radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, at, _radius, _statusId, _statusDuration);
        }
    }
}
