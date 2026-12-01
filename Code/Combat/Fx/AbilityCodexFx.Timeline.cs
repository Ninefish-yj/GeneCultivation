using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        // 订阅注册在静态初始化时机，运行期不重复注册；退订走 FxTimelineBus.Unsubscribe。
        static AbilityCodexFx()
        {
            FxTimelineBus.Subscribe(FxTimelinePhase.Impact, OnImpactPhase);
            FxTimelineBus.Subscribe(FxTimelinePhase.Residue, OnResiduePhase);
        }

        /// <summary>
        /// Impact 相位消费方：命中环 / 震屏 / 屏幕层 / 命中停帧 / 地形 / 形态专属命中痕迹。
        /// 原 SpawnImpact 第一段 Schedule 闭包体；派生量（环寿命/尺寸档/震屏/地形/停帧）
        /// 由快照内的 StageFx/Scale/Time 逐字段重算，数值与此前闭包一致。
        /// </summary>
        private static void OnImpactPhase(FxTimelineEvent e)
        {
            CodexStageFx fx = e.StageFx;
            if (fx == null) return;

            float ringLife = Mathf.Max(0.22f, (fx.Impact + fx.Settle * 0.6f) * e.Time);
            float r0 = Mathf.Max(0.04f, fx.Ring0 * e.Scale);
            float r1 = Mathf.Max(0.08f, fx.Ring1 * e.Scale);
            int shake = fx.Shake;
            int terrain = fx.Terrain;
            float hitStop = fx.HitStop;

            Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                ? CombatFxArt.Rings[Mathf.Clamp(r1 > 1.2f ? 2 : (r1 > 0.6f ? 1 : 0), 0, CombatFxArt.Rings.Length - 1)]
                : null;
            CombatFxParticle p = CombatFxCore.Spawn(ring, e.Point, Px, ringLife, FxLayer.Ground, 20);
            if (p != null)
            {
                p.Sized(r0, r1);
                ApplyFade(p, e.Tint, 0.75f, 0f);
                p.Spin = 20f;
            }
            ApplyShake(shake);
            int screenLvl = shake >= 3 ? 3 : (shake >= 2 || hitStop > 0f ? 2 : 0);
            if (screenLvl > 0) ScreenFxLayer.Impact(e.Tint, screenLvl);
            if (hitStop > 0f) CombatFxHitStop.Request(e.Point, hitStop);
            ApplyTerrain(e.Caster, e.Point, terrain);
            // 九种形态此前共用这一段，玩家分辨不出"被箭射中"和"被刀劈中"。
            PatternImpact(e.Caster, e.Point, e.Tint, fx, e.Scale, e.Time, e.Pattern);
        }

        /// <summary>
        /// Residue 相位消费方：残留贴花。原 SpawnImpact 第二段 Schedule 闭包体；
        /// residue 种类与 settle 由快照 StageFx/Time 重算。
        /// </summary>
        private static void OnResiduePhase(FxTimelineEvent e)
        {
            CodexStageFx fx = e.StageFx;
            if (fx == null) return;
            int residue = fx.Residue;
            if (residue <= 0) return;
            float settle = fx.Settle * e.Time;
            SpawnResidue(e.Point, e.Tint, residue, e.Scale, settle);
        }
    }
}
