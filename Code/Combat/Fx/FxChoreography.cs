// ============================================================
// 招式 → 图元编排（v0.28.47：13 阶 13 套）
// 结构：TierProfile[13] 定义每阶的"演出配方"（层数/数量/是否白闪等），
//       7 种招式形式各自消费该配方 → 同阶不同招、不同阶同招都不一样。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public enum FxForm { Light, Heavy, Lunge, Slash, Ranged, Domain, Ultimate }

    /// <summary>单阶演出配方</summary>
    internal struct TierProfile
    {
        public float Scale;      // 尺寸倍率
        public int Count;        // 粒子数量基准
        public int Layers;       // 环层数 0~3
        public bool Flash;       // 白闪 + 集中线
        public bool Beam;        // 竖向光束
        public bool Shatter;     // 碎裂图元
        public bool Halftone;    // 网点底纹
        public bool Emphasis;    // 强调记号
        public bool Shards;      // 碎片风暴
        public bool Sigil;       // 地面血脉纹路
    }

    public static class FxChoreography
    {
        private static int _tier;
        private static TierProfile _p;
        private static string _el = "";   // v0.28.58：本招式的原素（决定火星/爆点形状）

        // 13 阶配方（逐阶不同：低阶只有 1~2 层，高阶叠满）
        private static readonly TierProfile[] Profiles =
        {
            // 1  微醒
            new TierProfile { Scale = 0.85f, Count = 2, Layers = 1 },
            // 2
            new TierProfile { Scale = 0.88f, Count = 3, Layers = 1, Sigil = true },
            // 3
            new TierProfile { Scale = 0.92f, Count = 3, Layers = 1, Sigil = true, Emphasis = true },
            // 4  觉醒
            new TierProfile { Scale = 0.96f, Count = 4, Layers = 1, Sigil = true, Emphasis = true },
            // 5
            new TierProfile { Scale = 1.00f, Count = 5, Layers = 2, Sigil = true, Emphasis = true },
            // 6
            new TierProfile { Scale = 1.04f, Count = 6, Layers = 2, Sigil = true, Halftone = true },
            // 7
            new TierProfile { Scale = 1.08f, Count = 7, Layers = 2, Sigil = true, Halftone = true, Emphasis = true },
            // 8  蜕变
            new TierProfile { Scale = 1.12f, Count = 8, Layers = 2, Sigil = true, Halftone = true, Shatter = true },
            // 9
            new TierProfile { Scale = 1.16f, Count = 9, Layers = 3, Sigil = true, Halftone = true, Shatter = true, Emphasis = true },
            // 10
            new TierProfile { Scale = 1.20f, Count = 10, Layers = 3, Sigil = true, Halftone = true, Shatter = true, Flash = true },
            // 11 升华
            new TierProfile { Scale = 1.24f, Count = 11, Layers = 3, Sigil = true, Halftone = true, Shatter = true, Flash = true, Beam = true },
            // 12
            new TierProfile { Scale = 1.30f, Count = 12, Layers = 3, Sigil = true, Halftone = true, Shatter = true, Flash = true, Beam = true, Shards = true },
            // 13  超神：全套
            new TierProfile { Scale = 1.38f, Count = 14, Layers = 3, Sigil = true, Halftone = true, Shatter = true, Flash = true, Beam = true, Shards = true, Emphasis = true },
        };

        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            try
            {
                _el = pElement ?? "";
                _tier = Mathf.Clamp(pTier, 1, 13);
                _p = Profiles[_tier - 1];
                switch (pForm)
                {
                    case FxForm.Light: DoLight(pPos, pColor); break;
                    case FxForm.Heavy: DoHeavy(pPos, pColor); break;
                    case FxForm.Lunge: DoLunge(pPos, pColor); break;
                    case FxForm.Slash: DoSlash(pPos, pColor); break;
                    case FxForm.Ranged: DoRanged(pPos, pColor); break;
                    case FxForm.Domain: DoDomain(pPos, pColor); break;
                    case FxForm.Ultimate: DoUltimate(pPos, pColor); break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        // ---------- 积木 ----------
        private static float S(float v) { return v * _p.Scale * (Code.Combat.CombatBalance.Of(_tier).FxScale / 1f); }   // v0.28.82：乘定义表倍率

        private static void Ring(Vector2 pos, Color c, float from, float to, float life)
        {
            FxEase.Ring(ElementFxArt.Ring(_el), pos, 0f, life, FxLayer.Ground, 60, c, S(from), S(to));   // v0.28.63：原素专属环
        }

        private static void Rings(Vector2 pos, Color c, float from, float to)
        {
            for (int i = 0; i < _p.Layers; i++)
            {
                float k = 1f - i * 0.22f;
                    FxEase.Ring(ElementFxArt.Ring(_el), pos, 0f, 0.5f + i * 0.12f, i == 0 ? FxLayer.Ground : FxLayer.Over,
                    60 - i, c, S(from) * k, S(to) * k);
            }
        }

        private static void Sparks(Vector2 pos, Color c, int n, float speed)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                Sprite[] es = ElementFxArt.Sparks(_el);
                var s = FxEase.SpawnEased(es[UnityEngine.Random.Range(0, es.Length)],
                    pos, 0f, 0.3f, FxLayer.Top, 45, c, S(0.055f), S(0.018f), 0.3f);   // v0.29.1：粒子收小，别像放大贴图
                if (s != null) s.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed, 0f, 2.2f, 0f);
            }
        }

        private static void Rubble(Vector2 pos, Color c, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var d = FxEase.SpawnEased(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                    pos, 0f, 0.5f, FxLayer.Top, 44, new Color(c.r * 0.78f + 0.2f, c.g * 0.78f + 0.16f, c.b * 0.8f, 1f),
                    S(0.06f), S(0.025f), 0.25f);
                if (d != null) d.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(2f, 5f),
                    UnityEngine.Random.Range(2f, 4f), 1f, 7f);
            }
        }

        private static void Burst(Vector2 pos, Color c, float size)
        {
            var b = FxEase.SpawnEased(ElementFxArt.Burst(_el), pos, 0f, 0.3f, FxLayer.Top, 70, c, S(size) * 0.5f, S(size), 0.35f);
            if (b != null) b.Spin = UnityEngine.Random.Range(-40f, 40f);
        }

        private static void Accents(Vector2 pos, Color c)
        {
            // v0.28.86：丰富模式——补回多层漫画图元（命中星 + 闪光点）
            if (Code.Core.GeneCultivationConfig.EnableRichFx && _p.Layers >= 2)
            {
                try { CombatFxManga.HitStar(pos, c, _tier, 300f + _tier * 120f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { CombatFxManga.Sparkle(pos, c, _tier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            if (_p.Emphasis) CombatFxManga.Emphasis(pos, c, _tier);
            if (_p.Halftone) CombatFx.Halftone(pos, c, S(1.2f));
            if (_p.Shatter) CombatFx.Shatter(pos, c, _tier, _el, S(1.8f));   // v0.28.67：原素碎裂
            if (_p.Flash) { FxComposition.Cast(pos, c, _tier, _el, true); }   // v0.37.2: 意象组合，不再是白闪/放射线
            if (_p.Beam) CombatFxManga.Beam(pos, c, _tier);
            if (_p.Shards) CombatFxDirector.Schedule(0.1f, () => ShardStormFx.Play(pos, c, _tier));
            if (_tier >= 11) CombatFxDirector.Schedule(0.15f, () => CombatFx.VanillaDisasterByElement(pos, _tier, _el, null));   // v0.29.5：按原素借天灾
            if (_p.Sigil && _tier >= CombatFx.DomainUnlockTier) ElementSigilFx.Show(pos, null, c, _tier, 0.8f);   // v0.28.72：场域 6 阶才开
        }

        // ---------- 轻击 ----------
        private static void DoLight(Vector2 pos, Color c)
        {
            Burst(pos, c, 0.5f + _tier * 0.04f);
            Sparks(pos, c, _p.Count, 3.5f + _tier * 0.15f);
            Ring(pos, c, 0.12f, 0.4f + _tier * 0.03f, 0.3f);
            if (_p.Layers >= 2) Ring(pos, c, 0.3f, 0.8f, 0.4f);
            Accents(pos, c);
        }

        // ---------- 重击 ----------
        private static void DoHeavy(Vector2 pos, Color c)
        {
            Burst(pos, c, 0.8f + _tier * 0.07f);
            Rubble(pos, c, 2 + _p.Count / 3);
            Rings(pos, c, 0.3f, 1.1f + _tier * 0.06f);
            Sparks(pos, c, _p.Count / 2, 5f + _tier * 0.2f);
            Accents(pos, c);
        }

        // ---------- 突进 ----------
        private static void DoLunge(Vector2 pos, Color c)
        {
            var arc = FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0f, 0.24f, FxLayer.Over, 48, c,
                S(0.55f), S(0.95f + _tier * 0.03f), 0.3f);
            if (arc != null) arc.Rot = UnityEngine.Random.Range(-25f, 25f);
            if (_tier >= 4) CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), 3 + _tier / 3, 0.3f, c);
            if (_p.Layers >= 2) Ring(pos, c, 0.15f, 0.7f, 0.34f);
            Sparks(pos, c, _p.Count / 2, 4.5f);
            Accents(pos, c);
        }

        // ---------- 斩击 ----------
        private static void DoSlash(Vector2 pos, Color c)
        {
            int arcs = 1 + Mathf.Min(3, _tier / 4);
            for (int i = 0; i < arcs; i++)
            {
                var a = FxEase.SpawnEased(CombatFxArt.AnimSlash, pos + new Vector2(0f, 0.05f * i),
                    0f, 0.24f - i * 0.03f, FxLayer.Over, 48 - i, c,
                    S(0.6f - i * 0.06f), S(1.0f + i * 0.08f), 0.3f);
                if (a != null) { a.Rot = -90f + (i - 0.5f) * (20f + 8f * _tier); a.Spin = (1 - i) * 30f; }
            }
            if (_tier >= 3)
            {
                var tail = FxEase.SpawnEased(CombatFxArt.MangaSpeedLines[1], pos, 0f, 0.26f, FxLayer.Behind, 4,
                    new Color(c.r, c.g, c.b, 0.7f), S(0.6f), S(1.0f), 0.25f);
                if (tail != null) tail.Rot = UnityEngine.Random.Range(-18f, 18f);
            }
            Accents(pos, c);
        }

        // ---------- 远程 ----------
        private static void DoRanged(Vector2 pos, Color c)
        {
            FxEase.SpawnEased(CombatFxArt.Burst, pos, 0.08f, 0.22f, FxLayer.Over, 40, c, S(0.08f), S(0.26f + _tier * 0.01f), 0.3f);
            if (_p.Layers >= 2) Ring(pos, c, 0.08f, 0.45f, 0.3f);
            if (_tier >= 5)
            {
                int n = 1 + _tier / 5;
                for (int i = 0; i < n; i++)
                {
                    var g = FxEase.SpawnEased(CombatFxArt.Glint, pos + new Vector2(0f, 0.11f * i),
                        0f, 0.35f, FxLayer.Top, 34, c, S(0.045f), S(0.015f), 0.4f);
                    if (g != null) g.Moving(new Vector2(0f, 0.7f), 0f, 1.5f, 0f);
                }
            }
            Accents(pos, c);
        }

        // ---------- 领域 ----------
        private static void DoDomain(Vector2 pos, Color c)
        {
            if (_p.Halftone) CombatFx.Halftone(pos, c, S(1.1f + _tier * 0.06f));
            Rings(pos, c, 0.25f, 1.3f + _tier * 0.07f);
            int motes = 3 + _p.Count;
            for (int i = 0; i < motes; i++)
            {
                float ang = Mathf.PI * 2f / motes * i;
                Vector2 p = pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * S(1.0f + _tier * 0.05f);
                FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    p, 0f, 0.8f, FxLayer.Over, 26, c, S(0.045f), S(0.01f), 0.5f);
            }
            Accents(pos, c);
        }

        // ---------- 大招 ----------
        private static void DoUltimate(Vector2 pos, Color c)
        {
            if (_p.Flash) { FxComposition.Cast(pos, c, _tier, _el, true); }   // v0.37.2: 意象组合，不再是白闪/放射线
            CombatFxManga.HitStar(pos, c, _tier, 2000f + _tier * 200f);
            Rings(pos, c, 0.4f, 1.6f + _tier * 0.12f);
            Rubble(pos, c, 3 + _p.Count / 2);
            Sparks(pos, c, _p.Count, 6f + _tier * 0.3f);
            Burst(pos, c, 1.0f + _tier * 0.08f);
            Accents(pos, c);
        }
    }
}
