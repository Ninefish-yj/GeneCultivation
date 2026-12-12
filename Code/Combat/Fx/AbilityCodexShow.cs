using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 超能演出层：把一条图鉴条目的 Pattern / Art / 半径 / 颜色翻译成一串程序化图元粒子。
    /// 只读条目字段，不改结算；图元缺失时静默跳过，绝不阻断施法。
    /// 旧 396 条招式演出与终极编排已整层下线，这里是新口径重建的第一层。
    /// </summary>
    internal static class AbilityCodexShow
    {
        private const int OrderGround = 2;
        private const int OrderBody = 6;
        private const int OrderSpark = 7;

        internal static void Play(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Entry == null || World.world == null) return;
            try
            {
                AbilityCodexEntry e = pCtx.Entry;
                Vector2 center = pCtx.Center;
                if (!CombatFxCore.OnScreen(center, 0.5f)) return;

                Color tint = TintOf(e.Rgb);
                switch (e.Pattern)
                {
                    case AbilityFxPattern.Burst:
                        PlayBurst(pCtx, e, center, tint);
                        break;
                    case AbilityFxPattern.Beam:
                        PlayBeam(pCtx, e, center, tint);
                        break;
                    case AbilityFxPattern.Field:
                        PlayField(pCtx, e, center, tint);
                        break;
                    case AbilityFxPattern.Wave:
                        PlayWave(pCtx, e, center, tint);
                        break;
                    case AbilityFxPattern.Buff:
                        PlayBuff(pCtx, e, tint);
                        break;
                    default:
                        PlayBurst(pCtx, e, center, tint);
                        break;
                }
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[CodexShow] " + ex.Message);
            }
        }

        // 爆发：主图元放大淡出 + 两三点错位火花 + 大范围补地环与自上而下的火柱。
        private static void PlayBurst(AbilityCastContext pCtx, AbilityCodexEntry e, Vector2 center, Color tint)
        {
            Sprite art = AbilityCodexArt.TryResolve(e.Art);
            Sprite sec = AbilityCodexArt.TryResolve(e.SecondaryArt) ?? art;
            float tiles = Mathf.Clamp(e.Radius * 1.5f, 1.6f, 7f);

            Flash(art, center, tiles, 1.15f, tint, 0.50f, 1.72f, OrderBody);
            Flash(art, center, tiles * 0.42f, 0.55f, Color.Lerp(Color.white, tint, 0.35f), 0.8f, 1.15f, OrderSpark);

            // 尾焰：三团更慢更淡的余焰，把单次闪扩成一段有落差的散。
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * (e.Radius * 0.55f);
                Spark(sec, at, Mathf.Max(0.8f, tiles * 0.4f), 1.35f + i * 0.15f, tint);
            }

            if (e.Radius >= 5f)
            {
                Ring(center, tiles * 1.25f, 1.35f, tint, 2.3f);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 at = center + new Vector2((i - 1) * e.Radius * 0.45f, 0f);
                    Pillar(art, at, tiles * 0.8f, tint);
                }
            }
        }

        // 一线：沿施法者到落点密铺火花，落点补白热（不依赖纹理朝向，稳定）。
        private static void PlayBeam(AbilityCastContext pCtx, AbilityCodexEntry e, Vector2 center, Color tint)
        {
            Vector2 from = pCtx.Caster != null && pCtx.Caster.isAlive()
                ? pCtx.Caster.current_position
                : center - new Vector2(1f, 0f);
            Vector2 delta = center - from;
            float len = Mathf.Max(0.4f, delta.magnitude);

            Sprite art = AbilityCodexArt.TryResolve(e.Art);
            Sprite sec = AbilityCodexArt.TryResolve(e.SecondaryArt) ?? art;

            // 每格 6 点：点距小于柔光半径，视觉上连成一条光带。
            int steps = Mathf.Clamp(Mathf.RoundToInt(len * 6f), 4, 18);
            for (int i = 1; i <= steps; i++)
            {
                float k = i / (float)steps;
                // 生命沿光束递增：越靠近落点灭得越晚，形成一条从手边流过去的光带。
                Spark(sec, Vector2.Lerp(from, center, k), 1.05f, 0.42f + k * 0.34f,
                    i % 3 == 0 ? Color.Lerp(Color.white, tint, 0.35f) : tint);
            }
            Flash(art, center, Mathf.Clamp(e.Radius * 1.2f, 1.2f, 3f), 0.62f, tint, 0.85f, 1.35f, OrderSpark);
            Flash(art, center, Mathf.Clamp(e.Radius * 0.7f, 0.8f, 2f), 0.34f,
                Color.Lerp(Color.white, tint, 0.4f), 0.9f, 1.12f, OrderSpark);
        }

        // 场域：地环铺开 + 中心引燃 + 数点余烬上浮，时长按条目持续时间的六成（不设常驻，避免预算压力）。
        private static void PlayField(AbilityCastContext pCtx, AbilityCodexEntry e, Vector2 center, Color tint)
        {
            float tiles = Mathf.Clamp(e.Radius * 1.4f, 2f, 7f);
            Ring(center, tiles, Mathf.Clamp(e.Duration * 0.55f, 1.8f, 2.9f), tint, 2.1f);
            Ring(center, tiles * 0.55f, 1.15f, tint, 1.5f);

            Sprite ember = AbilityCodexArt.TryResolve(e.SecondaryArt)
                ?? AbilityCodexArt.TryResolve(e.Art);
            Flash(ember, center, tiles * 0.35f, 0.9f, tint, 0.7f, 1.2f, OrderSpark);
            Flash(ember, center, tiles * 0.22f, 0.45f, Color.Lerp(Color.white, tint, 0.4f), 0.7f, 1.0f, OrderSpark);

            int count = 5;
            for (int i = 0; i < count; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * e.Radius * 0.8f;
                var p = CombatFxCore.Spawn(ember, at, Px(ember, 0.55f),
                    Mathf.Clamp(e.Duration * 0.75f, 1.6f, 3.6f), FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Vel = new Vector2(Random.Range(-0.06f, 0.06f), Random.Range(0.16f, 0.3f));
                p.Drag = 0.8f;
                p.Size0 = 0.6f;
                p.Size1 = 0.25f;
                p.Grad = Fade(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 气浪：一圈快速扩开的环，压得比爆发矮。
        private static void PlayWave(AbilityCastContext pCtx, AbilityCodexEntry e, Vector2 center, Color tint)
        {
            float tiles = Mathf.Clamp(e.Radius * 1.6f, 2.2f, 7f);
            Ring(center, tiles, 1.0f, tint, 0.5f);
            Sprite sec = AbilityCodexArt.TryResolve(e.SecondaryArt);
            if (sec != null) Spark(sec, center, tiles * 0.3f, 0.8f, tint);
        }

        // 加持：脚下双层符环随行 + 心口三层白热 + 上浮余烬（"内燃"的观感核心）。
        private static void PlayBuff(AbilityCastContext pCtx, AbilityCodexEntry e, Color tint)
        {
            Actor caster = pCtx.Caster;
            if (caster == null || !caster.isAlive()) return;
            Vector2 at = caster.current_position;
            float radial = Mathf.Clamp(e.Radius, 2.4f, 4f) * 0.72f;
            float life = Mathf.Clamp(e.Duration * 0.7f, 2.2f, 3.8f);

            Sprite ring = AbilityCodexArt.TryResolve(e.Art) ?? CombatFxArt.AtomGroundDisc;
            Follow(ring, caster, at, radial, 0.70f, 1.12f, life, tint, 0.80f, 26f, FxLayer.Ground, OrderGround, 0.35f, 1.6f, 0.12f);
            Follow(ring, caster, at, radial, 0.55f, 0.66f, life, tint, 0.42f, -38f, FxLayer.Ground, OrderGround, 0.35f);

            Sprite ember = AbilityCodexArt.TryResolve(e.SecondaryArt) ?? ring;
            Vector2 chest = new Vector2(0f, -0.65f);

            // 心口三层：外晕 → 主色 → 白芯。
            Follow(ember, caster, at, 2.0f, 0.90f, 2.10f, 2.6f, tint, 0.70f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 2.2f, 0.16f);
            Follow(ember, caster, at, 1.2f, 0.60f, 1.30f, 1.9f, tint, 0.95f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 2.6f, 0.10f);
            Follow(ember, caster, at, 0.7f, 0.40f, 0.95f, 1.2f,
                Color.Lerp(Color.white, tint, 0.45f), 1f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 3.0f, 0.08f);

            for (int i = 0; i < 6; i++)
            {
                var p = CombatFxCore.Spawn(ember, at + Random.insideUnitCircle * 0.7f,
                    Px(ember, 0.55f), 2.6f, FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Vel = new Vector2(Random.Range(-0.04f, 0.04f), Random.Range(0.16f, 0.28f));
                p.Size0 = 0.7f;
                p.Size1 = 0.12f;
                p.Grad = Fade(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
                p.FollowActor = caster;
                p.FollowLag = 0.5f;
            }
        }

        // 跟随施法者的短命粒子：偏移量同时作为生成点与跟随锚点偏移。
        private static void Follow(Sprite sprite, Actor pCaster, Vector2 at, float tiles,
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

        // ---------- 基元 ----------

        private static void Flash(Sprite sprite, Vector2 at, float tiles, float life,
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

        private static void Spark(Sprite sprite, Vector2 at, float tiles, float life, Color tint)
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

        private static void Ring(Vector2 at, float tiles, float life, Color tint, float grow = 1.9f)        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            var p = CombatFxCore.Spawn(disc, at, Px(disc, tiles), life, FxLayer.Ground, OrderGround);
            if (p == null) return;
            p.Size0 = 0.35f;
            p.Size1 = Mathf.Max(0.6f, grow);
            p.Grad = FadeHold(tint, 0.7f);
            p.BlendMode = FxBlend.Additive;
        }

        // 火柱：纵向拉长的焰体，从上方砸向落点（"天亦可燃"的方向感）。
        private static void Pillar(Sprite sprite, Vector2 at, float tiles, Color tint)
        {
            if (sprite == null) return;
            var p = CombatFxCore.Spawn(sprite, at + new Vector2(0f, 3.2f), Px(sprite, tiles),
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

        // 驻留式淡出：前四成保持峰值，再衰退，避免"一出现就在灭"。
        private static Color[] FadeHold(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.45f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }

        private static Color[] Fade(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.6f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }

        private static float Px(Sprite sprite, float worldTiles)
        {
            if (sprite == null) return 0.1f;
            float texW = Mathf.Max(1f, sprite.rect.width);
            float ppu = Mathf.Max(1f, sprite.pixelsPerUnit);
            return worldTiles * ppu / (texW * 100f);
        }

        private static Color TintOf(uint rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
    }
}
