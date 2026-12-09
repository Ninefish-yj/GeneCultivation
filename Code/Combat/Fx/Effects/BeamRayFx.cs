using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>
        /// 贯穿光束视觉原语：施法者→目标一条分层光束（外辉光 / 主束 / 白核）+ 起手源点 + 沿线能量光点。
        /// 纯程序化图元（White 拉伸矩形，无新增烘焙贴图 / LineRenderer / Mesh / ParticleSystem）。
        /// 与挥砍破空线 SwooshLine、链电 Chain 分层并列；落点爆发与碎屑仍由条目 Detail/Impact 段负责，本语不重复。
        /// 性能 / 高倍速 / 离屏门槛与既有 Fx 门面一致。
        /// </summary>
        public static void BeamRay(Actor attacker, Vector2 from, Vector2 to, Color tint,
            int tier, float pScale = 1f, float pLife = 0f, float pDelay = 0f)
        {
            if (pScale <= 0f) pScale = 1f;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            try
            {
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                Vector2 delta = to - from;
                if (delta.sqrMagnitude < 0.04f) return;
                if (!CanFull(from) || !CanFull(to)) return;

                Vector2 dir = delta.normalized;
                Vector2 side = new Vector2(-dir.y, dir.x);
                float dist = delta.magnitude;
                Vector2 mid = (from + to) * 0.5f;
                // 矩形局部转正角，沿用 SwooshLine / 既有 Beam 白矩形口径（方向角 -90）。
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                Color c = attacker != null ? ElementTraceFx.ColorFor(attacker, tint) : tint;

                // 分级：高阶招式更粗、更亮、停留略久。
                float tierG = 1f + Mathf.Min(0.5f, tier * 0.05f);
                float life = pLife > 0f ? pLife : Mathf.Clamp(0.16f + tier * 0.012f, 0.16f, 0.28f);
                float thick = (0.055f + tier * 0.004f) * pScale * tierG;
                int motes = Code.Core.GeneCultivationConfig.EnableRichFx ? 4 : 2;
                const float px = 1f / 128f;

                // 1. 外辉光：宽、低透明、同色晕，寿命略长，Additive 铺出发光边缘。
                var glow = CombatFxCore.Spawn(CombatFxArt.White, mid, px, life * 1.15f, FxLayer.Top, 33);
                if (glow != null)
                {
                    glow.Rot = ang;
                    glow.Delay = pDelay;
                    glow.Sized(dist * 0.7f, dist);
                    glow.YRatio = thick * 2.6f / dist;
                    glow.Color(new Color(c.r, c.g, c.b, 0f),
                        new Color(c.r, c.g, c.b, 0.16f),
                        new Color(c.r, c.g, c.b, 0f));
                    glow.Blend(FxBlend.Additive);
                }

                // 2. 主束：中等厚度主光带，中段最亮、两端收隐。
                var main = CombatFxCore.Spawn(CombatFxArt.White, mid, px, life, FxLayer.Top, 34);
                if (main != null)
                {
                    main.Rot = ang;
                    main.Delay = pDelay;
                    main.Sized(dist * 0.75f, dist * 0.95f);
                    main.YRatio = thick / (dist * 0.95f);
                    main.Color(new Color(c.r, c.g, c.b, 0f),
                        new Color(c.r, c.g, c.b, Mathf.Min(1f, 0.55f)),
                        new Color(c.r, c.g, c.b, 0f));
                    main.Blend(FxBlend.Additive);
                }

                // 3. 白核：细而近白的亮芯，最短寿命，给光束一条"烧穿"的中心线。
                var core = CombatFxCore.Spawn(CombatFxArt.White, mid, px, life * 0.8f, FxLayer.Top, 35);
                if (core != null)
                {
                    core.Rot = ang;
                    core.Delay = pDelay;
                    core.Sized(dist * 0.6f, dist * 0.7f);
                    core.YRatio = thick * 0.45f / (dist * 0.7f);
                    Color white = new Color(1f, 1f, 1f, 0.92f);
                    core.Color(new Color(c.r, c.g, c.b, 0f), white, new Color(c.r, c.g, c.b, 0f));
                    core.Blend(FxBlend.Additive);
                }

                // 4. 起手源点：施法端一记亮团，收住光束起点，避免光束悬空。
                var source = CombatFxCore.Spawn(CombatFxArt.White, from, px, life * 0.7f, FxLayer.Top, 36);
                if (source != null)
                {
                    float src = thick * 2.2f;
                    source.Delay = pDelay;
                    source.Sized(src, src);
                    source.Color(new Color(1f, 1f, 1f, 0.9f), new Color(c.r, c.g, c.b, 0f));
                    source.Blend(FxBlend.Additive);
                }

                // 5. 沿线能量光点：沿束身 Lerp、侧向轻抖、错峰短寿命，表达能量流向目标。
                for (int i = 0; i < motes; i++)
                {
                    float t = (i + 1f) / (motes + 1f);
                    Vector2 at = Vector2.Lerp(from, to, t)
                        + side * UnityEngine.Random.Range(-0.12f, 0.12f) * thick;
                    var mote = CombatFxCore.Spawn(CombatFxArt.White, at, px, life * 0.6f, FxLayer.Top, 37 + i);
                    if (mote == null) continue;
                    mote.Delay = pDelay + 0.01f + t * 0.05f;
                    float ms = thick * UnityEngine.Random.Range(0.5f, 0.9f);
                    mote.Sized(ms, ms);
                    mote.Color(new Color(1f, 1f, 1f, 0.85f), new Color(c.r, c.g, c.b, 0f));
                    mote.Blend(FxBlend.Additive);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] BeamRay: " + e.Message);
            }
        }
    }
}
