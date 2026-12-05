using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        // 突破仪式演出（#319）：现有 t≥11 / t≥13 程序化链保持不动——t≥11 走 DragonSerpentFx.Start；
        // t≥13 走 CelestialAuraFx.Burst + DharmaFx.Begin + 成道白幕。高阶人形演出（人形虚影 /
        // 人形手绘帧书）属美术资源线：外部 HandDrawn 目录已出包，本轮不产资源、不新造图元/帧书；
        // 后续若强化程序化虚影，只复用既有 DragonSerpent / Celestial / Dharma 链等原语。
        public static void BreakthroughCeremony(Actor actor, int newTier, bool force = false)
        {
            try
            {
                if (actor == null || newTier < 1) return;
                if (!force && Code.Core.AnnualTickManager.IsHighSpeed) return;
                int t = Mathf.Clamp(newTier, 1, 13);
                // 突破演出自 A 级（6 阶）起触发；1-5 阶不播突破演出。
                if (t < 6) return;
                Vector2 pos = AnchorOf(actor, actor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset);
                Color c = TierColor(t);

                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.08f, 0.75f, FxLayer.Ground, 8, c,
                                0.30f, 1.1f + t * 0.06f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                if (t >= 11)
                {
                    try
                    {
                        DragonSerpentFx.Start(actor, c, new Color(1f, 0.95f, 0.75f), 2.0f);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                if (t >= 13)
                {
                    // 13 阶成道白幕闪光：非聚焦压暗，绕过聚焦总开关，走全屏白幕（非径向暗角）。
                    try { CombatFxCinema.Dim(0.35f, Color.white, 0.25f, vignette: false, gate: false); CombatFxCinema.Undim(0.45f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { CelestialAuraFx.Burst(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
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
