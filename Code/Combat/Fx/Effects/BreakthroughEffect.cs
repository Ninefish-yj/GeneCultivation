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
                EnsureArt();

                // v0.35.5: 突破只看"六边形印记"——去掉满屏白条(Focus)、火花喷溅、碎片风暴
                // 层级：① 原版小爆炸（很小，只做"有反应"的底）② 六边形印记（主体）③ 一圈冲击环（贴地）
                // v0.36.1: no vanilla explosion at all for ascension/deep awakening

                // 主体：六边形印记（一次性，0.85~1.5 格，随阶位略大）
                try { CombatFx.HexSeal(pos, c, t, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 贴地冲击环：只留一圈，半径克制
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.08f, 0.75f, FxLayer.Ground, 8, c,
                                0.30f, 1.1f + t * 0.06f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 13 阶保留"超神"仪式感（压暗 + 轻震），不再叠加天灾/碎片
                if (t >= 13)
                {
                    try { CombatFxCinema.Dim(0.35f, Color.white, 0.25f); CombatFxCinema.Undim(0.45f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { World.world.startShake(0.18f, 0.05f, 0.3f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] BreakthroughCeremony: " + e.Message);
            }
        }
    }
}
