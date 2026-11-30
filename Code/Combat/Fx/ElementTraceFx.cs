
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static class ElementTraceFx
    {
        private struct Palette { public Color Main; public Color Accent; }

        private static readonly Dictionary<string, Palette> _palette = new Dictionary<string, Palette>
        {
            { "fire",     new Palette { Main = new Color(1.00f, 0.42f, 0.16f), Accent = new Color(1.00f, 0.82f, 0.35f) } },
            { "ice",      new Palette { Main = new Color(0.42f, 0.80f, 1.00f), Accent = new Color(0.85f, 0.97f, 1.00f) } },
            { "thunder",  new Palette { Main = new Color(0.62f, 0.42f, 1.00f), Accent = new Color(0.95f, 0.90f, 1.00f) } },
            { "wood",     new Palette { Main = new Color(0.32f, 0.82f, 0.30f), Accent = new Color(0.78f, 0.95f, 0.55f) } },
            { "earth",    new Palette { Main = new Color(0.72f, 0.55f, 0.32f), Accent = new Color(0.92f, 0.80f, 0.52f) } },
            { "metal",    new Palette { Main = new Color(0.80f, 0.84f, 0.90f), Accent = new Color(0.97f, 0.98f, 1.00f) } },
            { "water",    new Palette { Main = new Color(0.35f, 0.65f, 1.00f), Accent = new Color(0.70f, 0.90f, 1.00f) } },
            { "wind",     new Palette { Main = new Color(0.55f, 0.92f, 0.82f), Accent = new Color(0.92f, 1.00f, 0.98f) } },
            { "light",    new Palette { Main = new Color(1.00f, 0.85f, 0.40f), Accent = new Color(1.00f, 1.00f, 0.85f) } },
            { "dark",     new Palette { Main = new Color(0.45f, 0.30f, 0.65f), Accent = new Color(0.72f, 0.55f, 0.95f) } },
            { "space",    new Palette { Main = new Color(0.45f, 0.45f, 0.95f), Accent = new Color(0.80f, 0.75f, 1.00f) } },
            { "spirit",   new Palette { Main = new Color(0.45f, 0.85f, 0.85f), Accent = new Color(0.88f, 0.98f, 0.98f) } },
            { "blood",    new Palette { Main = new Color(0.85f, 0.20f, 0.28f), Accent = new Color(1.00f, 0.55f, 0.55f) } },
            { "machine",  new Palette { Main = new Color(0.70f, 0.72f, 0.78f), Accent = new Color(0.55f, 0.95f, 1.00f) } }
        };

        private static readonly Color Fallback = new Color(0.80f, 0.85f, 1.00f);

        private static readonly HashSet<string> _boostSaturation = new HashSet<string>
        {
            "ice", "thunder", "wood", "wind", "light", "spirit"
        };
        private const float BOOST_SAT = 0.18f;

        private static Color BoostSaturation(string pElement, Color pColor)
        {
            if (string.IsNullOrEmpty(pElement) || !_boostSaturation.Contains(pElement)) return pColor;
            Color.RGBToHSV(pColor, out float h, out float s, out float v);
            s = Mathf.Clamp01(s + BOOST_SAT);
            Color c = Color.HSVToRGB(h, s, v);
            c.a = pColor.a;
            return c;
        }

        internal sealed class ElemCacheEntry
        {
            public string Element;
            public Color Color;
            public bool HasColor;
            public int ProtoVersion;
            public float Expire;
        }

        private const float ELEM_CACHE_TTL = 2f;
        private const int ELEM_CACHE_PRUNE_AT = 256;

        internal static readonly Dictionary<Actor, ElemCacheEntry> _elemCache =
            new Dictionary<Actor, ElemCacheEntry>();
        private static readonly List<Actor> _pruneBuf = new List<Actor>();

        public static string PrimaryElement(Actor pActor)
        {
            if (pActor == null) return null;
            return GetCacheEntry(pActor).Element;
        }

        private static ElemCacheEntry GetCacheEntry(Actor pActor)
        {
            float now = Time.unscaledTime;
            int ver = AbilityCodexIdentity.Version;
            ElemCacheEntry e;
            if (_elemCache.TryGetValue(pActor, out e) && now < e.Expire && e.ProtoVersion == ver) return e;

            e = new ElemCacheEntry { Expire = now + ELEM_CACHE_TTL, ProtoVersion = ver };
            e.Element = ComputePrimaryElement(pActor);

            Palette pal;
            if (!string.IsNullOrEmpty(e.Element) && _palette.TryGetValue(e.Element, out pal))
            {
                e.Color = BoostSaturation(e.Element, pal.Main);
                e.HasColor = true;
            }

            _elemCache[pActor] = e;
            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT) PruneElemCache(now);
            return e;
        }

        private static void PruneElemCache(float now)
        {
            _pruneBuf.Clear();
            foreach (var kv in _elemCache)
            {
                if (kv.Key == null || now >= kv.Value.Expire) _pruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _pruneBuf.Count; i++) _elemCache.Remove(_pruneBuf[i]);
            _pruneBuf.Clear();

            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT * 2) _elemCache.Clear();
        }

        private static string ComputePrimaryElement(Actor pActor)
        {
            try
            {
                if (pActor == null) return null;
                AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
                return entry != null ? CodexElement(entry) : null;
            }
            catch (System.Exception) { return null; }
        }

        private static string CodexElement(AbilityCodexEntry e)
        {
            switch (e.Art ?? "")
            {
                case "DetailedFireVortex":
                case "Flame": return "fire";
                case "DetailedIceLotus":
                case "IceCrystal": return "ice";
                case "DetailedStormCloud":
                case "Bolt": return "thunder";
                case "DetailedWaterSpout":
                case "Vapor":
                case "Wave": return "water";
                case "DetailedWindCyclone":
                case "WindEdge": return "wind";
                case "DetailedRockSpikes":
                case "DetailedDebrisCone":
                case "Rock": return "earth";
                case "DetailedMetalLotus":
                case "MetalEdge": return "metal";
                case "DetailedWorldTree":
                case "Vine": return "wood";
                case "DetailedHolyWheel":
                case "DetailedHealingBloom":
                case "DetailedRuneMandal":
                case "DetailedSealArray":
                case "HolyRay":
                case "Prism": return "light";
                case "DetailedAbyssRift":
                case "ShadowArc":
                case "DetailedPoisonBloom": return "dark";
                case "DetailedVoidDistortion":
                case "DetailedTimeHourglass":
                case "DetailedStarChart":
                case "Hourglass":
                case "Star": return "space";
                case "DetailedSoulLantern":
                case "DetailedSoulChain":
                case "BoneScythe": return "spirit";
                case "DetailedBloodMoon":
                case "BloodDrop": return "blood";
            }

            switch (e.Series)
            {
                case AbilitySeries.Space:
                case AbilitySeries.Time: return "space";
                case AbilitySeries.Death: return "spirit";
                case AbilitySeries.Life:
                case AbilitySeries.Fate: return "light";
                case AbilitySeries.Machine: return "metal";
                default: return null;
            }
        }

        public static string ElementId(Actor pActor)
        {
            try
            {
                return PrimaryElement(pActor);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }

        public static Color ColorFor(Actor pActor, Color pFallback)
        {
            if (pActor == null) return pFallback;
            var e = GetCacheEntry(pActor);
            return e.HasColor ? e.Color : pFallback;
        }
        public static Color Primary(Actor pActor)
        {
            if (pActor == null) return Fallback;
            try
            {
                Palette pal;
                var entry = GetCacheEntry(pActor);
                if (!string.IsNullOrEmpty(entry.Element) && _palette.TryGetValue(entry.Element, out pal)) return BoostSaturation(entry.Element, pal.Main);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            try
            {
                List<string> els = CultivationData.GetUnlockedElements(pActor);
                if (els != null)
                {
                    foreach (string raw in els)
                    {
                        if (string.IsNullOrEmpty(raw)) continue;
                        string id = raw.ToLowerInvariant();
                        foreach (var kv in _palette)
                        {
                            if (id.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) return BoostSaturation(id, kv.Value.Main);
                        }
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return Fallback;
        }

        public static Color Accent(Actor pActor)
        {
            if (pActor == null) return Fallback;
            try
            {
                Palette pal;
                var entry = GetCacheEntry(pActor);
                if (!string.IsNullOrEmpty(entry.Element) && _palette.TryGetValue(entry.Element, out pal)) return pal.Accent;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            try
            {
                List<string> els = CultivationData.GetUnlockedElements(pActor);
                if (els != null)
                {
                    foreach (string raw in els)
                    {
                        if (string.IsNullOrEmpty(raw)) continue;
                        string id = raw.ToLowerInvariant();
                        foreach (var kv in _palette)
                        {
                            if (id.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) return kv.Value.Accent;
                        }
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return Fallback;
        }

        public static void OnHit(Actor pAttacker, Vector2 pPos, int pTier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, 0.5f)) return;
                Color main = Primary(pAttacker);
                Color accent = Accent(pAttacker);
                Residue(pPos, main, accent, pTier);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Residue(Vector2 pPos, Color pMain, Color pAccent, int pTier)
        {
            try
            {
                CombatFxCore.Spawn(CombatFxArt.Rings[0], pPos, 0.09f, 1.4f, FxLayer.Ground, 60)
                    .Color(pMain, new Color(pMain.r, pMain.g, pMain.b, 0f))
                    .Sized(0.35f + pTier * 0.03f, 0.10f);

                int motes = 2 + Mathf.Min(3, pTier / 5);
                for (int i = 0; i < motes; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 drift = new Vector2(Mathf.Cos(ang) * 0.35f, Mathf.Abs(Mathf.Sin(ang)) * 0.25f);
                    CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pPos, 0.1f, 0.9f + UnityEngine.Random.Range(0f, 0.6f), FxLayer.Over, 26)
                        .Color(pAccent, new Color(pAccent.r, pAccent.g, pAccent.b, 0f))
                        .Sized(0.03f, 0.012f)
                        .Moving(drift, 0.35f, 1.2f, -0.15f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}