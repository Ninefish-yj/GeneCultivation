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
            Color tint, float size0, float size1, int order)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at, Px(sprite, tiles), life, FxLayer.Behind, order);
            if (p == null) return;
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
        internal static void Ring(Vector2 at, float tiles, float life, Color tint, float grow = 1.9f)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            var p = CombatFxCore.Spawn(disc, at, Px(disc, tiles), life, FxLayer.Ground, OrderGround);
            if (p == null) return;
            p.Size0 = 0.35f;
            p.Size1 = Mathf.Max(0.6f, grow);
            p.Grad = FadeHold(tint, 0.7f);
            p.BlendMode = FxBlend.Additive;
        }

        /// <summary>火柱：纵向拉长的焰体，从上方砸向落点。</summary>
        internal static void Pillar(Sprite sprite, Vector2 at, float tiles, Color tint, float drop = 3.2f)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at + new Vector2(0f, drop), Px(sprite, tiles),
                0.95f, FxLayer.Behind, OrderSpark);
            if (p == null) return;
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
            float tiles, float life, Color tint)
        {
            if (sprite == null) return;
            steps = Mathf.Clamp(steps, 2, 18);
            for (int i = 1; i <= steps; i++)
            {
                float k = i / (float)steps;
                var p = CombatFxCore.Spawn(sprite, Vector2.Lerp(from, to, k), Px(sprite, tiles),
                    life * (0.5f + k * 0.6f), FxLayer.Behind, OrderSpark);
                if (p == null) continue;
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
