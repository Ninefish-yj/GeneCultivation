// ============================================================
// 文件: Effects/BreakthroughEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 境界突破仪式。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>境界突破仪式，按阶位分档（1-2 火花、3-4 双环、5-6 纹章、7-8 碎裂、
        /// 9-10 三环、11 光柱、12 碎星雷击、13 压暗震屏）。</summary>
        public static void BreakthroughCeremony(Actor actor, int newTier)
        {
            try
            {
                if (actor == null || newTier < 1) return;
                // v0.47.13：高倍速下跳过突破仪式（纯观感；突破链本身已由队列限流）
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                int t = Mathf.Clamp(newTier, 1, 13);
                Vector2 pos = AnchorOf(actor, actor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset);
                Color c = TierColor(t);
                // v0.35.5: 突破只看"六边形印记"——去掉满屏白条(Focus)、火花喷溅、碎片风暴
                // v0.36.1: no vanilla explosion at all for ascension/deep awakening

                // 贴地冲击环：只留一圈，半径克制
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.08f, 0.75f, FxLayer.Ground, 8, c,
                                0.30f, 1.1f + t * 0.06f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 11 阶及以上（登神/超神）：程序化样条光龙盘旋环绕，纯几何图元无手绘帧书
                if (t >= 11)
                {
                    try
                    {
                        DragonSerpentFx.Start(actor, c, new Color(1f, 0.95f, 0.75f), 2.0f);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                // 13 阶保留"超神"仪式感（压暗），不再叠加天灾/碎片；突破不请求相机震屏
                if (t >= 13)
                {
                    try { CombatFxCinema.Dim(0.35f, Color.white, 0.25f); CombatFxCinema.Undim(0.45f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    // v1.0.5：超神成道瞬间，诸星自体内炸开一圈（之后转为常驻绕身）
                    try { CelestialAuraFx.Burst(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    // v1.0.7：长袍法相从地里撑起，5.4 秒后化散（一次性，不常驻）
                    try { DharmaFx.Begin(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] BreakthroughCeremony: " + e.Message);
            }
        }
    }
}
