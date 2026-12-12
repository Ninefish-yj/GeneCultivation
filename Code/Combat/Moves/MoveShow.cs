using UnityEngine;
using Code.Combat.Fx;
using Code.Data;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 普通招式的打击演出：按招式形态在接触点出一组极短图元。
    /// 与超能演出（AbilityCodexShow）分开，是因为招式是高频低耗的接触动作，
    /// 只需要"打中了"的一眼，不需要一条完整法术演出。
    /// </summary>
    internal static class MoveShow
    {
        internal static void Play(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, int tier, Color tint)
        {
            if (move == null || by == null) return;
            if (!CombatFxCore.OnScreen(targetPos, 0.6f)) return;

            float scale = move.Weight == MoveWeight.Ultimate ? 1.5f
                : move.Weight == MoveWeight.Heavy ? 1.25f : 1.0f;

            switch (move.Kind)
            {
                case MoveKind.Slash: Arc(pos, targetPos, tint, scale); break;
                case MoveKind.Strike: Impact(targetPos, tint, scale); break;
                case MoveKind.Lunge: Trail(pos, targetPos, tint, scale); break;
                case MoveKind.Blast: Blast(targetPos, tint, scale); break;
                case MoveKind.Beam: Beam(pos, targetPos, tint, scale); break;
                case MoveKind.Chain: Chain(pos, targetPos, tint, scale); break;
                case MoveKind.Domain: Domain(targetPos, tint, scale); break;
                default: FootRipple(pos, tint, scale); break;   // Summon / Heal / Buff
            }
        }

        // 斩：沿挥击方向铺一段弧，越远离手越淡，读作一道刀光。
        private static void Arc(Vector2 from, Vector2 to, Color tint, float scale)
        {
            Vector2 dir = SafeDir(from, to);
            Vector2 side = new Vector2(-dir.y, dir.x);
            Sprite glint = CombatFxArt.Glint;
            float len = Mathf.Clamp(Vector2.Distance(from, to), 0.6f, 3.2f) * scale;
            for (int i = 0; i < 4; i++)
            {
                float k = (i + 1) / 4f;
                float bow = Mathf.Sin(k * Mathf.PI) * 0.32f * len * 0.5f;
                Vector2 at = from + dir * (len * k) + side * bow;
                var p = CombatFxCore.Spawn(glint, at, FxScale.Px(glint, 0.5f * scale), 0.16f + k * 0.06f,
                    FxLayer.Top, 7);
                if (p == null) continue;
                p.Snap = true;
                p.LengthScale = 2.2f;
                p.WidthScale = 0.28f;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                p.Size0 = 0.75f;
                p.Size1 = 0.95f - k * 0.3f;
                p.Grad = FadeTo(tint, 0.9f - k * 0.25f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 打：落点一记重闪，加一圈很短的地面冲击环。
        private static void Impact(Vector2 at, Color tint, float scale)
        {
            Sprite[] stars = CombatFxArt.HitStars;
            if (stars != null && stars.Length > 0)
            {
                var p = CombatFxCore.Spawn(stars, at, FxScale.Px(stars[0], 0.9f * scale), 0.30f, FxLayer.Top, 8);
                if (p != null)
                {
                    p.Snap = true;
                    p.Size0 = 0.65f;
                    p.Size1 = 1.45f;
                    p.Rot = UnityEngine.Random.Range(0f, 360f);
                    p.Grad = FadeTo(tint, 0.95f);
                    p.BlendMode = FxBlend.Additive;
                }
            }
            Ring(at, 0.9f * scale, 0.34f, tint, 1.8f);
        }

        // 突进：沿途三点速度线，读作冲过去。
        private static void Trail(Vector2 from, Vector2 to, Color tint, float scale)
        {
            Vector2 dir = SafeDir(from, to);
            float len = Mathf.Clamp(Vector2.Distance(from, to), 0.5f, 4f);
            Sprite[] sparks = CombatFxArt.Sparks;
            if (sparks == null || sparks.Length == 0) return;
            for (int i = 0; i < 3; i++)
            {
                float k = 0.35f + i * 0.22f;
                var p = CombatFxCore.Spawn(sparks, Vector2.Lerp(from, to, k),
                    FxScale.Px(sparks[0], 0.45f * scale), 0.22f, FxLayer.Top, 7);
                if (p == null) continue;
                p.Vel = dir * (len * 3.2f);
                p.Drag = 1.2f;
                p.LengthScale = 1.8f;
                p.WidthScale = 0.5f;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                p.Size0 = 0.55f;
                p.Size1 = 0.15f;
                p.Grad = FadeTo(tint, 0.8f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 轰：落点爆开，一团实心加一圈环。
        private static void Blast(Vector2 at, Color tint, float scale)
        {
            Sprite burst = CombatFxArt.Burst;
            var p = CombatFxCore.Spawn(burst, at, FxScale.Px(burst, 1.1f * scale), 0.42f, FxLayer.Top, 6);
            if (p != null)
            {
                p.Size0 = 0.45f;
                p.Size1 = 1.6f;
                p.Grad = FadeTo(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }
            Ring(at, 1.4f * scale, 0.55f, tint, 2.2f);
        }

        // 射：沿方向每格四点，点在小尺寸下连成线。
        private static void Beam(Vector2 from, Vector2 to, Color tint, float scale)
        {
            float len = Mathf.Max(0.4f, Vector2.Distance(from, to));
            Sprite[] sparks = CombatFxArt.Sparks;
            if (sparks == null || sparks.Length == 0) return;
            int steps = Mathf.Clamp(Mathf.RoundToInt(len * 4f), 3, 14);
            for (int i = 1; i <= steps; i++)
            {
                float k = i / (float)steps;
                var p = CombatFxCore.Spawn(sparks, Vector2.Lerp(from, to, k),
                    FxScale.Px(sparks[0], 0.75f * scale), 0.20f + k * 0.20f, FxLayer.Top, 7);
                if (p == null) continue;
                p.Size0 = 1.0f;
                p.Size1 = 0.4f;
                p.Grad = FadeTo(i % 3 == 0 ? Color.Lerp(Color.white, tint, 0.4f) : tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 连：三点折返，读作连着抽。
        private static void Chain(Vector2 from, Vector2 to, Color tint, float scale)
        {
            Vector2 dir = SafeDir(from, to);
            Vector2 side = new Vector2(-dir.y, dir.x);
            Sprite glint = CombatFxArt.Glint;
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = Vector2.Lerp(from, to, 0.45f + i * 0.2f) + side * ((i % 2 == 0) ? 0.22f : -0.22f) * scale;
                var p = CombatFxCore.Spawn(glint, at, FxScale.Px(glint, 0.45f * scale), 0.16f, FxLayer.Top, 8);
                if (p == null) continue;
                p.Snap = true;
                p.Size0 = 0.6f;
                p.Size1 = 1.1f;
                p.Grad = FadeTo(tint, 0.9f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 域：脚下铺一圈环，中心一点引燃。
        private static void Domain(Vector2 at, Color tint, float scale)
        {
            Ring(at, 2.2f * scale, 0.75f, tint, 2.0f);
            Sprite[] stars = CombatFxArt.HitStars;
            if (stars == null || stars.Length == 0) return;
            var p = CombatFxCore.Spawn(stars, at, FxScale.Px(stars[0], 0.6f * scale), 0.5f, FxLayer.Behind, 6);
            if (p != null)
            {
                p.Snap = true;
                p.Size0 = 0.5f;
                p.Size1 = 1.3f;
                p.Grad = FadeTo(tint, 0.8f);
                p.BlendMode = FxBlend.Additive;
            }
        }

        // 起手类：脚下涟漪，不抢目标位的画面。
        private static void FootRipple(Vector2 at, Color tint, float scale)
        {
            Ring(at, 1.1f * scale, 0.5f, tint, 1.6f);
        }

        private static void Ring(Vector2 at, float tiles, float life, Color tint, float grow)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            if (disc == null) return;
            var p = CombatFxCore.Spawn(disc, at, FxScale.Px(disc, tiles), life, FxLayer.Ground, 2);
            if (p == null) return;
            p.Size0 = 0.3f;
            p.Size1 = Mathf.Max(0.5f, grow);
            p.Grad = FadeTo(tint, 0.6f);
            p.BlendMode = FxBlend.Additive;
        }

        private static Vector2 SafeDir(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            if (d.sqrMagnitude < 0.0001f) return new Vector2(1f, 0f);
            return d.normalized;
        }

        private static Color[] FadeTo(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.5f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }
    }
}
