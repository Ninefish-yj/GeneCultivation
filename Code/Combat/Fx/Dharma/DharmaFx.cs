using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DharmaFx
    {
        private sealed class Show
        {
            public Actor Actor;
            public Vector2 Anchor;
            public float Age;
            public GameObject Root;
            public SpriteRenderer Glow;
            public SpriteRenderer Skirt;
            public SpriteRenderer Torso;
            public SpriteRenderer Tassel;
            public SpriteRenderer Core;
            public SpriteRenderer[] Ribbons;
        }

        private static readonly List<Show> _shows = new List<Show>(2);
        private static Transform _root;
        private static int _groundLayer = int.MinValue;

        internal static bool Enabled
        {
            get
            {
                try { return Code.Core.GeneCultivationConfig.EnableDharmaFigure; }
                catch { return false; }
            }
        }

        public static int LiveCount { get { return _shows.Count; } }


        public static void Begin(Actor pActor)
        {
            if (!Enabled || pActor == null) return;
            if (pActor.data == null) return;

            long id = pActor.data.id;
            for (int i = 0; i < _shows.Count; i++)
            {
                if (_shows[i].Actor != null && _shows[i].Actor.data != null
                    && _shows[i].Actor.data.id == id)
                {
                    _shows[i].Age = 0f;
                    return;
                }
            }

            var show = new Show
            {
                Actor = pActor,
                Anchor = pActor.current_position,
                Age = 0f
            };
            if (!Build(show)) return;
            _shows.Add(show);
        }

        private static bool Build(Show pShow)
        {
            var go = new GameObject("GeneDharma");
            go.transform.SetParent(Root(), false);
            pShow.Root = go;

            pShow.Glow = NewSR(go.transform, "glow", 30008);
            pShow.Glow.sprite = DharmaArt.Core;

            pShow.Skirt = NewSR(go.transform, "skirt", 30011);
            pShow.Skirt.sprite = DharmaArt.Skirt;

            pShow.Ribbons = new SpriteRenderer[DharmaFigure.RibbonCount];
            for (int i = 0; i < pShow.Ribbons.Length; i++)
            {
                pShow.Ribbons[i] = NewSR(go.transform, "ribbon" + i, 30012 + i % 3);
                pShow.Ribbons[i].sprite = DharmaArt.Ribbon(i);
            }

            pShow.Tassel = NewSR(go.transform, "tassel", 30016);
            pShow.Tassel.sprite = DharmaArt.Tassel;

            pShow.Torso = NewSR(go.transform, "torso", 30015);
            pShow.Torso.sprite = DharmaArt.Torso;

            pShow.Core = NewSR(go.transform, "core", 30017);
            pShow.Core.sprite = DharmaArt.Core;
            return true;
        }

        private static Transform Root()
        {
            if (_root != null) return _root;
            var go = new GameObject("GeneDharmaRoot");
            Object.DontDestroyOnLoad(go);
            _root = go.transform;
            return _root;
        }

        private static SpriteRenderer NewSR(Transform pParent, string pName, int pOrder)
        {
            var item = new GameObject(pName);
            item.transform.SetParent(pParent, false);
            SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = GroundLayer();
            sr.sortingOrder = pOrder;
            sr.enabled = false;
            return sr;
        }


        public static void Tick(float pDt)
        {
            if (_shows.Count == 0) return;

            for (int i = _shows.Count - 1; i >= 0; i--)
            {
                Show s = _shows[i];
                s.Age += pDt;
                if (s.Age >= DharmaFigure.Duration || !Place(s, pDt))
                {
                    if (s.Root != null) Object.Destroy(s.Root);
                    _shows.RemoveAt(i);
                }
            }
        }

        private static bool Place(Show pShow, float pDt)
        {
            if (pShow.Root == null) return false;
            float age = pShow.Age;
            float alpha = DharmaFigure.Alpha(age);
            if (alpha <= 0.001f) return true;

            if (pShow.Actor != null && pShow.Actor.isAlive())
            {
                float follow = 1f - Mathf.Exp(-pDt * 1.2f);
                pShow.Anchor = Vector2.Lerp(pShow.Anchor, pShow.Actor.current_position, follow);
            }

            float grow = DharmaFigure.Grow(age);
            float expand = DharmaFigure.Expand(age);
            Vector2 anchor = pShow.Anchor;

            if (pShow.Glow != null)
            {
                float gs = 9f * Mathf.Clamp01(age / 1.2f) * expand;
                Place(pShow.Glow, anchor, gs, 0f, 0.30f * alpha);
            }

            if (pShow.Torso != null)
            {
                float h = DharmaFigure.Height * grow * expand;
                float w = h * 0.667f;
                PlaceSized(pShow.Torso, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow),
                    w, h, 0f, alpha);
            }

            if (pShow.Skirt != null)
            {
                float h = DharmaFigure.RibbonLength * 1.02f * grow * expand;
                PlaceSized(pShow.Skirt, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow),
                    18f, h, 0f, 0.94f * alpha);
            }

            if (pShow.Ribbons != null)
            {
                for (int i = 0; i < pShow.Ribbons.Length; i++)
                {
                    SpriteRenderer sr = pShow.Ribbons[i];
                    if (sr == null) continue;
                    float k = DharmaFigure.RibbonGrow(i, age);
                    if (k <= 0.01f) { SetVisible(sr, false); continue; }

                    float len = DharmaFigure.RibbonLength * DharmaFigure.RibbonLengthMul(i) * k * expand;
                    float wMul = DharmaFigure.RibbonWidthMul(i) * (0.35f + 0.65f * k);
                    Vector2 hang = anchor + new Vector2(DharmaFigure.RibbonHangX(i), DharmaFigure.WaistHeight * grow);
                    float rot = DharmaFigure.RibbonAngle(i, age);
                    PlaceSized(sr, hang, 6f * wMul, len, rot, 0.92f * alpha);
                }
            }

            if (pShow.Tassel != null)
            {
                float k = Mathf.Clamp01(age / 0.9f);
                float len = 7f * k * expand;
                float rot = DharmaFigure.TasselAngle(age);
                PlaceSized(pShow.Tassel, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow - 0.2f),
                    4f, len, rot, 0.95f * alpha);
            }

            if (pShow.Core != null)
            {
                float pulse = DharmaFigure.CorePulse(age);
                float size = 2.6f * pulse * grow * expand;
                Place(pShow.Core, anchor + new Vector2(0f, DharmaFigure.CoreHeight * grow), size,
                    age * 8f, pulse * alpha);
            }

            return true;
        }

        private static void Place(SpriteRenderer pSR, Vector2 pPos, float pSize, float pRot, float pAlpha)
        {
            PlaceSized(pSR, pPos, pSize, pSize, pRot, pAlpha);
        }

        private static void PlaceSized(SpriteRenderer pSR, Vector2 pPos, float pWidth, float pHeight,
            float pRot, float pAlpha)
        {
            if (pSR == null) return;
            Transform tr = pSR.transform;
            tr.position = new Vector3(pPos.x, pPos.y, 0f);
            tr.localRotation = Quaternion.Euler(0f, 0f, pRot);
            tr.localScale = new Vector3(Mathf.Max(0.001f, pWidth), Mathf.Max(0.001f, pHeight), 1f);
            pSR.color = new Color(1f, 1f, 1f, Mathf.Clamp01(pAlpha));
            if (!pSR.enabled) pSR.enabled = true;
        }

        private static void SetVisible(SpriteRenderer pSR, bool pOn)
        {
            if (pSR != null && pSR.enabled != pOn) pSR.enabled = pOn;
        }


        public static void Clear()
        {
            for (int i = 0; i < _shows.Count; i++)
            {
                if (_shows[i].Root != null) Object.Destroy(_shows[i].Root);
            }
            _shows.Clear();
            DharmaArt.Clear();
        }

        private static int GroundLayer()
        {
            if (_groundLayer != int.MinValue) return _groundLayer;
            int id = -1;
            try
            {
                if (World.world != null)
                {
                    var wr = World.world.GetComponent<SpriteRenderer>();
                    if (wr != null) id = wr.sortingLayerID;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (id < 0) id = SortingLayer.NameToID("MapOverlay");
            if (!SortingLayer.IsValid(id)) id = SortingLayer.NameToID("Objects");
            if (!SortingLayer.IsValid(id)) id = 0;
            _groundLayer = id;
            return id;
        }
    }
}
