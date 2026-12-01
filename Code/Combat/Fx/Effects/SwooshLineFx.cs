using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>
        /// 独立「挥砍破空线」原语：沿出手方向的短寿命拉伸细线，中段明亮、两端暗收，轻微顺向漂移。
        /// 与月牙弧刃（WeaponArc/SlashArc）、背景放射速度线（SpeedLines）分层并列，互不替代。
        /// 仅复用既有 White 拉伸矩形，不新增烘焙 Sprite / Mesh / LineRenderer / ParticleSystem。
        /// </summary>
        public static void SwooshLine(Actor attacker, Vector2 from, Vector2 to, Color tint, int tier, float pScale = 1f)
        {
            if (pScale <= 0f) pScale = 1f;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            try
            {
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                Vector2 dir = to - from;
                if (dir.sqrMagnitude < 0.04f) return;
                if (!CanFull(from) || !CanFull(to)) return;
                dir.Normalize();

                Vector2 mid = (from + to) * 0.5f;
                mid.y += FxAnchors.BodyCenterOffset;
                Color c = attacker != null ? ElementTraceFx.ColorFor(attacker, tint) : tint;

                float dist = Vector2.Distance(from, to);
                float length = Mathf.Clamp(dist, 0.6f, 1.6f) * pScale * (1f + Mathf.Min(0.25f, tier * 0.02f));
                float thickness = (0.07f + tier * 0.003f) * pScale;
                float life = 0.13f + Mathf.Min(0.05f, tier * 0.004f);
                // 矩形局部 Y 轴对齐出手方向（沿用 SpeedLines 的旋入口径）。
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

                // 整线打底：全段暗线，寿命内快速衰减。
                var baseLine = CombatFxCore.Spawn(CombatFxArt.White, mid, 1f, life, FxLayer.Over, 8);
                if (baseLine != null)
                {
                    baseLine.Rot = ang;
                    baseLine.Sized(length, length);
                    baseLine.YRatio = thickness / length;
                    baseLine.Color(new Color(c.r, c.g, c.b, 0.22f), new Color(c.r, c.g, c.b, 0f));
                    baseLine.Moving(dir * 2.0f, 0f, 1.5f, 0f);
                }

                // 中段亮芯：更短更亮的核心段，视觉上中段最亮。
                float coreLen = length * 0.55f;
                var core = CombatFxCore.Spawn(CombatFxArt.White, mid, 1f, life * 0.8f, FxLayer.Over, 9);
                if (core != null)
                {
                    core.Rot = ang;
                    core.Sized(coreLen, coreLen);
                    core.YRatio = (thickness * 0.7f) / coreLen;
                    core.Color(new Color(c.r, c.g, c.b, 0.6f), new Color(c.r, c.g, c.b, 0f));
                    core.Moving(dir * 2.6f, 0f, 1.5f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SwooshLine: " + e.Message);
            }
        }
    }
}
