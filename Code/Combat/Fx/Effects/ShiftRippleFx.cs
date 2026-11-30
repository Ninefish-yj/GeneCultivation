using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class ShiftRippleFx
    {
        private static readonly Color CoolEdge = new Color(0.930f, 1.000f, 1.000f, 1f);

        private const int MaxPerFrame = 6;

        private const int RichLiveCap = 700;

        private static int _frame = -1;
        private static int _count;


        internal static void Play(Vector2 pFrom, Vector2 pTo, Color pTint, bool pSpace)
        {
            if (!Accept(pFrom, pTo)) return;
            Departure(pFrom, pTint, pSpace);
            Landing(pTo, pTint, pSpace, pFrom);
        }

        internal static void PlaySwap(Vector2 pA, Vector2 pB, Color pTint)
        {
            if (!Accept(pA, pB)) return;
            Landing(pA, pTint, true, pB);
            Landing(pB, pTint, true, pA);
        }

        internal static void PlayLight(Vector2 pAt, Color pTint)
        {
            if (!CombatFxCore.OnScreen(pAt, 6f)) return;
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length == 0) return;
            Ring(rings[1], pAt, Mix(pTint, CoolEdge, 0.55f), 0.45f, 1.90f, 0.32f, 5, 0.55f, -46f);
        }


        private static bool Accept(Vector2 pA, Vector2 pB)
        {
            if (!CombatFxCore.OnScreen(pA, 8f) && !CombatFxCore.OnScreen(pB, 8f)) return false;
            int f = Time.frameCount;
            if (f != _frame) { _frame = f; _count = 0; }
            if (_count >= MaxPerFrame) return false;
            _count++;
            return true;
        }

        private static bool Rich
        {
            get
            {
                return (int)Code.Core.PerfGovernor.Current <= (int)Code.Core.PerfGovernor.Tier.Balanced
                       && CombatFxCore.Live < RichLiveCap;
            }
        }


        private static void Departure(Vector2 pAt, Color pTint, bool pSpace)
        {
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length < 2) return;

            Color edge = pSpace ? Mix(pTint, CoolEdge, 0.70f) : Mix(pTint, CoolEdge, 0.30f);

            Ring(rings[0], pAt, edge, 2.60f, 0.55f, 0.30f, 7, 0.72f, -78f, 1f, true);
            Ring(rings[1], pAt, edge, 1.80f, 0.20f, 0.24f, 7, 0.55f, 110f, 1f, true);

            Sprite dot = Dot;
            if (dot != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(dot, pAt, 1f / 100f, 0.16f, FxLayer.Ground, 8);
                if (p != null)
                    p.Sized(0.90f, 0.12f).Color(Color.white, new Color(edge.r, edge.g, edge.b, 0f));
            }

            if (!Rich) return;
            Sprite spark = CombatFxArt.AtomSpark;
            if (spark == null) return;
            for (int i = 0; i < 3; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 at = pAt + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * Random.Range(0.7f, 1.1f);
                CombatFxParticle p = CombatFxCore.Spawn(spark, at, 1f / 100f, 0.24f, FxLayer.Over, 8);
                if (p == null) continue;
                Vector2 v = (pAt - at) * 6f;
                p.Sized(0.14f, 0.05f).Moving(v, 0f, 5.5f)
                 .Color(new Color(edge.r, edge.g, edge.b, 0.9f), new Color(edge.r, edge.g, edge.b, 0f));
            }
        }


        private static void Landing(Vector2 pAt, Color pTint, bool pSpace, Vector2 pFrom)
        {
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length < 3) return;

            Color edge = pSpace ? Mix(pTint, CoolEdge, 0.70f) : Mix(pTint, CoolEdge, 0.30f);
            Color cool = Mix(CoolEdge, pTint, 0.20f);
            bool rich = Rich;

            Ring(rings[2], pAt, Mix(pTint, CoolEdge, 0.35f), 1.40f, 5.00f, 0.70f, 4, 0.30f, 14f, 0.42f);

            Ring(rings[0], pAt, edge, 0.90f, 3.60f, 0.54f, 6, 0.95f, 26f, 1f, true);

            Ring(rings[1], pAt, cool, 0.60f, 2.40f, 0.38f, 6, 0.80f, -52f, 1f, true);

            try
            {
                CombatFxParticle q = CombatFxCore.Spawn(rings[0], pAt, 1f / 100f, 0.16f, FxLayer.Top, 7);
                if (q != null)
                {
                    q.Sized(0.70f, 2.60f);
                    q.Rot = Random.Range(0f, 360f);
                    q.Spin = 40f;
                    q.Color(new Color(cool.r, cool.g, cool.b, 0.85f), new Color(cool.r, cool.g, cool.b, 0f));
                }
            }
            catch (System.Exception) { }

            if (rich)
            {
                Sprite seam = CombatFxArt.AtomFoldSeam;
                if (seam != null)
                {
                    CombatFxParticle p = CombatFxCore.Spawn(seam, pAt, 1f / 100f, 0.26f, FxLayer.Ground, 6);
                    if (p != null)
                    {
                        Vector2 d = pAt - pFrom;
                        p.Rot = d.sqrMagnitude > 0.001f
                            ? Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f
                            : Random.Range(0f, 360f);
                        p.Sized(1.60f, 3.30f);
                        p.YRatio = 0.85f;
                        p.Color(new Color(cool.r, cool.g, cool.b, 0.55f), new Color(cool.r, cool.g, cool.b, 0f));
                    }
                }
            }

            Sprite dot = Dot;
            if (dot != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(dot, pAt, 1f / 100f, 0.20f, FxLayer.Over, 8);
                if (p != null)
                    p.Sized(1.10f, 0.22f).Color(Color.white, new Color(cool.r, cool.g, cool.b, 0f));
            }

            if (!rich) return;
            Sprite spark = CombatFxArt.AtomSpark;
            if (spark == null) return;
            for (int i = 0; i < 4; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 at = pAt + dir * 0.35f;
                CombatFxParticle p = CombatFxCore.Spawn(spark, at, 1f / 100f, 0.30f, FxLayer.Over, 8);
                if (p == null) continue;
                p.Sized(0.16f, 0.04f).Moving(dir * Random.Range(2.6f, 4.2f), 0f, 4.5f)
                 .Color(new Color(cool.r, cool.g, cool.b, 0.85f), new Color(cool.r, cool.g, cool.b, 0f));
            }
        }


        private static Sprite Dot
        {
            get
            {
                Sprite[] dust = CombatFxArt.Dust;
                return dust != null && dust.Length > 1 ? dust[1] : null;
            }
        }

        private static void Ring(Sprite pSpr, Vector2 pAt, Color pC,
            float pFrom, float pTo, float pLife, int pOrder, float pAlpha,
            float pSpin = 0f, float pYRatio = 1f, bool pHold = false)
        {
            if (pSpr == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pSpr, pAt, 1f / 100f, pLife, FxLayer.Ground, pOrder);
            if (p == null) return;
            p.Sized(pFrom, pTo);
            p.YRatio = pYRatio;
            p.Rot = Random.Range(0f, 360f);
            p.Spin = pSpin;
            Color on = new Color(pC.r, pC.g, pC.b, pAlpha);
            Color off = new Color(pC.r, pC.g, pC.b, 0f);
            if (pHold) p.Color(on, on, on, off);
            else p.Color(on, off);
        }

        private static Color Mix(Color a, Color b, float t)
        {
            return new Color(Mathf.Lerp(a.r, b.r, t), Mathf.Lerp(a.g, b.g, t), Mathf.Lerp(a.b, b.b, t), 1f);
        }
    }
}
