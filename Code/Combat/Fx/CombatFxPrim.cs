using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 演出基元：把"一次闪现、一点火花、一圈地环、一根火柱、一段跟随"这些最小演出单位收在一处。
    /// 途径演出与招式演出共用同一套基元，避免两份实现各自漂移。
    /// 只负责生成粒子，不读条目字段、不做分派。
    /// </summary>
    internal static class CombatFxPrim
    {
        internal const int OrderGround = 2;
        internal const int OrderBody = 6;
        internal const int OrderSpark = 7;

        /// <summary>定点闪现：主图元放大淡出，带驻留段（不在一出现就灭）。</summary>
        internal static void Flash(Sprite sprite, Vector2 at, float tiles, float life,
            Color tint, float size0, float size1, int order, float pDelay = 0f)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at, Px(sprite, tiles), life, FxLayer.Behind, order);
            if (p == null) return;
            p.Delay = pDelay;
            p.Snap = true;
            p.Size0 = size0;
            p.Size1 = size1;
            p.Grad = FadeHold(tint, 0.95f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>漂浮火花：随机初速、拖拽衰减、缩到点。</summary>
        internal static void Spark(Sprite sprite, Vector2 at, float tiles, float life, Color tint)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at, Px(sprite, tiles), life, FxLayer.Behind, OrderSpark);
            if (p == null) return;
            p.Vel = new Vector2(Random.Range(-0.12f, 0.12f), Random.Range(0.05f, 0.22f));
            p.Drag = 0.7f;
            p.Size0 = 0.75f;
            p.Size1 = 0.15f;
            p.Grad = Fade(tint, 0.9f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>贴地扩散环：从极小扩到 grow 倍，作为范围的可读边界。</summary>
        internal static void Ring(Vector2 at, float tiles, float life, Color tint, float grow = 1.9f, float pDelay = 0f)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            var p = CombatFxCore.Spawn(disc, at, Px(disc, tiles), life, FxLayer.Ground, OrderGround);
            if (p == null) return;
            p.Delay = pDelay;
            p.Size0 = 0.35f;
            p.Size1 = Mathf.Max(0.6f, grow);
            p.Grad = FadeHold(tint, 0.7f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>火柱：纵向拉长的焰体，从上方砸向落点。</summary>
        internal static void Pillar(Sprite sprite, Vector2 at, float tiles, Color tint, float drop = 3.2f, float pDelay = 0f)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at + new Vector2(0f, drop), Px(sprite, tiles),
                0.95f, FxLayer.Behind, OrderSpark);
            if (p == null) return;
            p.Delay = pDelay;
            p.LengthScale = 2.4f;
            p.WidthScale = 0.32f;
            p.Vel = new Vector2(0f, -2.1f);
            p.Drag = 0.35f;
            p.Size0 = 0.9f;
            p.Size1 = 0.55f;
            p.Grad = Fade(tint, 0.9f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>跟随施法者的粒子（符环随行、心口内燃）。</summary>
        internal static void Follow(Sprite sprite, Actor pCaster, Vector2 at, float tiles,
            float size0, float size1, float life, Color color, float alpha, float spin,
            FxLayer layer, int order, float lag, float pulseFreq = 0f, float pulseAmp = 0f)
        {
            if (sprite == null) return;
            Vector2 offset = new Vector2(0f, -0.65f);
            Vector2 spawnAt = at + offset;
            var p = CombatFxCore.Spawn(sprite, spawnAt, Px(sprite, tiles), life, layer, order);
            if (p == null) return;
            p.Size0 = size0;
            p.Size1 = size1;
            p.Spin = spin;
            p.Grad = Fade(color, alpha);
            p.BlendMode = FxBlend.Additive;
            p.FollowActor = pCaster;
            p.FollowOffset = offset;
            p.FollowLag = lag;
            if (pulseFreq > 0f)
            {
                p.PulseFreq = pulseFreq;
                p.WaveAmp = pulseAmp;
            }
        }

        /// <summary>收拢式聚气：从大缩到小，作为起手段（与 Flash 方向相反）。</summary>
        internal static void Gather(Sprite sprite, Vector2 at, float tiles, float life,
            Color tint, float from, float to)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at, Px(sprite, tiles), life, FxLayer.Behind, OrderSpark);
            if (p == null) return;
            p.Snap = true;
            p.Size0 = from;
            p.Size1 = to;
            p.Grad = FadeHold(tint, 0.8f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>定向拖影：沿给定方向铺一串递减火花，用于位移留痕与刀光迟滞。</summary>
        internal static void Trail(Sprite sprite, Vector2 from, Vector2 to, int steps,
            float tiles, float life, Color tint, float pFlight = 0f)
        {
            if (sprite == null) return;
            steps = Mathf.Clamp(steps, 2, 18);
            for (int i = 1; i <= steps; i++)
            {
                float k = i / (float)steps;
                var p = CombatFxCore.Spawn(sprite, Vector2.Lerp(from, to, k), Px(sprite, tiles),
                    life * (0.5f + k * 0.6f), FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Delay = pFlight * k;
                p.Size0 = 0.85f * (1f - k * 0.45f);
                p.Size1 = 0.15f;
                p.Grad = Fade(tint, 0.85f * (0.4f + k * 0.6f));
                p.BlendMode = FxBlend.Additive;
            }
        }

        /// <summary>贴地残痕：留在地上不动的暗色痕迹，用于焦土与落脚灰。</summary>
        internal static void Scorch(Vector2 at, float tiles, float life, Color tint)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            if (disc == null) return;
            var p = CombatFxCore.Spawn(disc, at, Px(disc, tiles), life, FxLayer.Ground, OrderGround - 1);
            if (p == null) return;
            p.Snap = true;
            p.Size0 = 0.8f;
            p.Size1 = 1.05f;
            p.Grad = FadeHold(new Color(tint.r * 0.45f, tint.g * 0.35f, tint.b * 0.3f, 1f), 0.62f);
            p.BlendMode = FxBlend.Normal;
        }

        /// <summary>
        /// 过顶刀弧：沿二次贝塞尔逐段铺拉伸光条，按 t 递增延时，形成一口气从身后上方挥到落点的轨迹。
        /// 头段近白、尾段压暗，宽度按正弦收放，读作一道有厚度的余烬巨弧。
        /// </summary>
        internal static void Arc(Vector2 p0, Vector2 pControl, Vector2 p1, int pSegments, float tiles,
            float life, Color pHead, Color pTail, float sweep, float widthScale)
        {
            Sprite[] sparks = CombatFxArt.Sparks;
            Sprite bar = sparks != null && sparks.Length > 4 ? sparks[4] : null;
            if (bar == null) return;
            pSegments = Mathf.Clamp(pSegments, 4, 24);
            for (int i = 0; i < pSegments; i++)
            {
                float t = (i + 0.5f) / pSegments;
                Vector2 pos = Bezier(p0, pControl, p1, t);
                Vector2 tan = BezierTangent(p0, pControl, p1, t);
                var p = CombatFxCore.Spawn(bar, pos, Px(bar, tiles), life, FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Delay = sweep * t;
                p.Rot = Mathf.Atan2(tan.y, tan.x) * Mathf.Rad2Deg - 90f;
                p.Size0 = 1f;
                p.Size1 = 0.5f;
                p.LengthScale = 3.4f;
                p.WidthScale = widthScale * Mathf.Lerp(0.45f, 1f, Mathf.Sin(t * Mathf.PI));
                p.Grad = Fade(Color.Lerp(pHead, pTail, t * t), Mathf.Lerp(1f, 0.5f, t));
                p.BlendMode = FxBlend.Additive;
            }
        }

        /// <summary>地面裂纹：以落点为中心放射的细长锐光，压扁后铺在地面层。</summary>
        internal static void Crack(Vector2 at, float tiles, int pCount, float life, Color tint, float pDelay = 0f)
        {
            Sprite[] sparks = CombatFxArt.Sparks;
            Sprite bar = sparks != null && sparks.Length > 3 ? sparks[3] : null;
            if (bar == null) return;
            pCount = Mathf.Clamp(pCount, 3, 16);
            for (int i = 0; i < pCount; i++)
            {
                float ang = (i + Random.Range(-0.35f, 0.35f)) / pCount * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.42f);
                var p = CombatFxCore.Spawn(bar, at + dir * tiles * 0.26f, Px(bar, tiles * 0.9f), life,
                    FxLayer.Ground, OrderGround);
                if (p == null) continue;
                p.Delay = pDelay + Random.Range(0f, 0.05f);
                p.Rot = ang * Mathf.Rad2Deg - 90f;
                p.Size0 = 0.9f;
                p.Size1 = 0.45f;
                p.LengthScale = 4.2f;
                p.WidthScale = 0.62f;
                p.Grad = Fade(Color.Lerp(Color.white, tint, 0.35f), 0.9f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        /// <summary>
        /// 贴地扬尘：沿 pDir 方向低矮滚开的尘团，边滚边放大后沉降。
        /// pRise &gt; 0 时改为被热气托着上浮的余烟，放大倍率由 pGrow 控制。
        /// </summary>
        internal static void Dust(Vector2 at, float pDir, float tiles, float life, Color tint, float pDelay = 0f,
            float pRise = 0f, float pGrow = 1.25f)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            if (disc == null) return;
            var p = CombatFxCore.Spawn(disc, at, Px(disc, tiles), life, FxLayer.Ground, OrderGround);
            if (p == null) return;
            p.Delay = pDelay;
            p.Vel = new Vector2(pDir * Random.Range(0.55f, 0.85f), Random.Range(0.02f, 0.07f) + pRise);
            p.Drag = pRise > 0f ? 1.1f : 1.6f;
            p.Size0 = 0.35f;
            p.Size1 = pGrow;
            p.Grad = FadeHold(new Color(tint.r * 0.5f + 0.16f, tint.g * 0.42f + 0.13f, tint.b * 0.36f + 0.10f, 1f), 0.42f);
            p.BlendMode = FxBlend.Normal;
        }

        private static Vector2 Bezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }

        private static Vector2 BezierTangent(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            return 2f * (1f - t) * (p1 - p0) + 2f * t * (p2 - p1);
        }

        internal static Color[] FadeHold(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.45f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }

        internal static Color[] Fade(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.6f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }

        internal static float Px(Sprite sprite, float worldTiles) => FxScale.Px(sprite, worldTiles);

        internal static Color TintOf(uint rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
    }
}
