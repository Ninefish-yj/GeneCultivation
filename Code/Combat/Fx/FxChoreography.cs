
using UnityEngine;

namespace Code.Combat.Fx
{
    public enum FxForm { Light, Heavy, Lunge, Slash, Ranged, Domain, Ultimate }

    internal struct TierProfile
    {
        public float Scale;
        public int Count;
        public int Layers;
        public bool Flash;
        public bool Beam;
        public bool Shatter;
        public bool Emphasis;
        public bool Shards;
        public bool Sigil;
    }

    public static class FxChoreography
    {
        private static int _tier;
        private static TierProfile _p;
        private static string _el = "";

        private static readonly TierProfile[] Profiles =
        {
            new TierProfile { Scale = 0.85f, Count = 2, Layers = 1 },
            new TierProfile { Scale = 0.88f, Count = 3, Layers = 1, Sigil = true },
            new TierProfile { Scale = 0.92f, Count = 3, Layers = 1, Sigil = true, Emphasis = true },
            new TierProfile { Scale = 0.96f, Count = 4, Layers = 1, Sigil = true, Emphasis = true },
            new TierProfile { Scale = 1.00f, Count = 5, Layers = 2, Sigil = true, Emphasis = true },
            new TierProfile { Scale = 1.04f, Count = 6, Layers = 2, Sigil = true },
            new TierProfile { Scale = 1.08f, Count = 7, Layers = 2, Sigil = true, Emphasis = true },
            new TierProfile { Scale = 1.12f, Count = 8, Layers = 2, Sigil = true, Shatter = true },
            new TierProfile { Scale = 1.16f, Count = 9, Layers = 3, Sigil = true, Shatter = true, Emphasis = true },
            new TierProfile { Scale = 1.20f, Count = 10, Layers = 3, Sigil = true, Shatter = true, Flash = true },
            new TierProfile { Scale = 1.24f, Count = 11, Layers = 3, Sigil = true, Shatter = true, Flash = true, Beam = true },
            new TierProfile { Scale = 1.30f, Count = 12, Layers = 3, Sigil = true, Shatter = true, Flash = true, Beam = true, Shards = true },
            new TierProfile { Scale = 1.38f, Count = 14, Layers = 3, Sigil = true, Shatter = true, Flash = true, Beam = true, Shards = true, Emphasis = true },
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

        private static float S(float v) { return v * _p.Scale * (Code.Combat.CombatBalance.Of(_tier).FxScale / 1f); }

        private static void Ring(Vector2 pos, Color c, float from, float to, float life, float delay = 0f)
        {
            var p = FxEase.Ring(ElementFxArt.Ring(_el), pos, 0f, life, FxLayer.Ground, 60, c, S(from), S(to));
            if (p != null)
            {
                p.SizeCurve(0.35f, 1.06f, 1f);
                if (delay > 0f) p.Delay = delay;
            }
        }

        private static void Rings(Vector2 pos, Color c, float from, float to)
        {
            for (int i = 0; i < _p.Layers; i++)
            {
                float k = 1f - i * 0.22f;
                var p = FxEase.Ring(ElementFxArt.Ring(_el), pos, 0f, 0.5f + i * 0.12f,
                    i == 0 ? FxLayer.Ground : FxLayer.Over, 60 - i, c, S(from) * k, S(to) * k);
                if (p != null)
                {
                    p.SizeCurve(0.35f, 1.06f, 1f);
                    if (i > 0) p.Delay = 0.045f * i;
                }
            }
        }

        private static void Sparks(Vector2 pos, Color c, int n, float speed)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                Sprite[] es = ElementFxArt.Sparks(_el);
                var s = FxEase.SpawnEased(es[UnityEngine.Random.Range(0, es.Length)],
                    pos, 0f, 0.3f, FxLayer.Top, 45, c, S(0.055f), S(0.018f), 0.3f);
                if (s != null)
                {
                    s.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed, 0f, 2.2f, 0f);
                    s.Delay = UnityEngine.Random.Range(0f, 0.05f);
                }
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
            var b = FxEase.SpawnThrow(ElementFxArt.Burst(_el), pos, 0f, 0.3f, FxLayer.Top, 70, c,
                S(size) * 0.5f, S(size), Vector2.zero, 0.55f, 3.2f, 0f, false, 0.35f);
            if (b != null)
            {
                b.Spin = UnityEngine.Random.Range(-40f, 40f);
                b.Punch();
            }
        }

        private static void Accents(Vector2 pos, Color c)
        {
            if (_p.Shatter) CombatFx.Shatter(pos, c, _tier, _el, S(1.8f));
            if (_p.Flash) { FxComposition.Cast(pos, c, _tier, _el, true); }
            if (_p.Shards) CombatFxDirector.Schedule(0.1f, () => ShardStormFx.Play(pos, c, _tier));
            if (_tier >= 11) CombatFxDirector.Schedule(0.15f, () => CombatFx.VanillaDisasterByElement(pos, _tier, _el, null));
            if (_p.Sigil && _tier >= CombatFx.DomainUnlockTier) ElementSigilFx.Show(pos, null, c, _tier, 0.8f);
        }

        private static void DoLight(Vector2 pos, Color c)
        {
            Burst(pos, c, 0.5f + _tier * 0.04f);
            Sparks(pos, c, _p.Count, 3.5f + _tier * 0.15f);
            Ring(pos, c, 0.12f, 0.4f + _tier * 0.03f, 0.3f);
            if (_p.Layers >= 2) Ring(pos, c, 0.3f, 0.8f, 0.4f);
            Accents(pos, c);
        }

        private static void DoHeavy(Vector2 pos, Color c)
        {
            Burst(pos, c, 0.8f + _tier * 0.07f);
            Rubble(pos, c, 2 + _p.Count / 3);
            Rings(pos, c, 0.3f, 1.1f + _tier * 0.06f);
            Sparks(pos, c, _p.Count / 2, 5f + _tier * 0.2f);
            Accents(pos, c);
        }

        private static void DoLunge(Vector2 pos, Color c)
        {
            if (_tier >= 4) CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), 3 + _tier / 3, 0.3f, c);
            if (_p.Layers >= 2) Ring(pos, c, 0.15f, 0.7f, 0.34f);
            Sparks(pos, c, _p.Count / 2, 4.5f);
            Accents(pos, c);
        }

        private static void DoSlash(Vector2 pos, Color c)
        {
            Accents(pos, c);
        }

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

        private static void DoDomain(Vector2 pos, Color c)
        {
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

        private static void DoUltimate(Vector2 pos, Color c)
        {
            if (_p.Flash) { FxComposition.Cast(pos, c, _tier, _el, true); }
            Rings(pos, c, 0.4f, 1.6f + _tier * 0.12f);
            Rubble(pos, c, 3 + _p.Count / 2);
            Sparks(pos, c, _p.Count, 6f + _tier * 0.3f);
            Burst(pos, c, 1.0f + _tier * 0.08f);
            Accents(pos, c);
        }
    }
}
