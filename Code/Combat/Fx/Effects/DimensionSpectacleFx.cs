using System;
using Code.Core;
using Code.Combat.Fx.PixelFx;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 维度空间奇观演出（C 方向表现层）：只负责把"在哪发生"变成主世界看得见的画面，
    /// 全部复用既有程序化像素特效（极光/神光/祝福/虚空之眼/降临/大爆炸），不引入新贴图。
    /// 内容层（Code/Dimension）通过 FxBridge 委托调用，World→Combat 不产生 using。
    /// </summary>
    public static class DimensionSpectacleFx
    {
        private const string FxAurora = "aurora";
        private const string FxGodRays = "god-rays";
        private const string FxBlessing = "blessing";
        private const string FxVoidOrb = "void-orb";
        private const string FxWarpIn = "warp-in";
        private const string FxBigExplosion = "big-explosion";

        /// <summary>把维度奇观演出入口挂到 FxBridge（幂等，重复调用无副作用）。</summary>
        public static void Register()
        {
            FxBridge.DimensionStageOpenFx = PlayStageOpen;
            FxBridge.DimensionStageDeclineFx = PlayStageDecline;
            FxBridge.DimensionTideFx = PlayTide;
            FxBridge.DimensionRiftOmenFx = PlayRiftOmen;
            FxBridge.DimensionInvasionOmenFx = PlayInvasionOmen;
            FxBridge.DimensionUpgradeFx = PlayUpgrade;
            FxBridge.DimensionLifeformFx = PlayLifeform;
            FxBridge.DimensionInvaderFx = PlayInvader;
            FxBridge.DimensionInvaderBurstFx = PlayInvaderBurst;
        }

        // 空间升档 / 小世界承继：青白天穹极光 + 贯地神光 + 祝福光柱，三层叠加成"一方世界落成"。
        private static void PlayStageOpen(Vector2 pPos)
        {
            SafePlay(FxAurora, pPos, 2.6f, 0.08f, 0.85f, 0f);
            SafePlay(FxGodRays, pPos, 2.4f, 0.05f, 0.85f, 0.1f);
            SafePlay(FxBlessing, pPos, 2.2f, 0.02f, 0.9f, 0f);
        }

        // 空间崩解 / 无主遗迹：一抹黯淡的紫青极光，天色像缺了一块。
        private static void PlayStageDecline(Vector2 pPos)
        {
            SafePlay(FxAurora, pPos, 2.2f, 0.78f, 0.55f, 0f);
        }

        // 能量潮汐：青蓝极光笼住空间之主所在，随后一圈柔光落地。
        private static void PlayTide(Vector2 pPos)
        {
            SafePlay(FxAurora, pPos, 2.0f, 0.05f, 0.7f, 0f);
            SafePlay(FxBlessing, pPos, 1.6f, 0.05f, 0.8f, 0f);
        }

        // 空间裂缝前兆：天幕泛紫，虚空之眼在云后若隐若现。
        private static void PlayRiftOmen(Vector2 pPos)
        {
            SafePlay(FxAurora, pPos, 2.4f, 0.72f, 0.5f, 0f);
            SafePlay(FxVoidOrb, pPos, 0.5f, 0f, 0.35f, 0.6f);
        }

        // 虚空入侵前兆：虚空之眼悬在头顶，天边压来暗紫极光。
        private static void PlayInvasionOmen(Vector2 pPos)
        {
            SafePlay(FxVoidOrb, pPos, 0.7f, 0f, 0.65f, 0f);
            SafePlay(FxAurora, pPos, 2.0f, 0.78f, 0.4f, 0.2f);
        }

        private static void PlayUpgrade(Vector2 pPos)
        {
            SafePlay(FxBlessing, pPos, 1.2f, 0.05f, 0.8f, 0f);
        }

        private static void PlayLifeform(Vector2 pPos)
        {
            SafePlay(FxBlessing, pPos, 1.8f, 0.1f, 0.9f, 0f);
            SafePlay(FxGodRays, pPos, 1.2f, 0.1f, 0.6f, 0f);
        }

        private static void PlayInvader(Vector2 pPos)
        {
            SafePlay(FxWarpIn, pPos, 1.2f, 0.75f, 0.9f, 0f);
        }

        private static void PlayInvaderBurst(Vector2 pPos)
        {
            SafePlay(FxBigExplosion, pPos, 1.0f, 0.75f, 0.9f, 0f);
        }

        private static void SafePlay(string pEffectId, Vector2 pPos, float pScale, float pHue, float pAlpha, float pDelay)
        {
            try
            {
                PxStage.Play(pEffectId, pPos, pScale, pHue, pAlpha, pDelay, 0f,
                    PxRenderLayer.Overlay, null, true);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacleFx", e); }
        }
    }
}