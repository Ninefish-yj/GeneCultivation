using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class UltimateCanvas
    {
        private readonly Color32[] _px;
        private readonly int _w;
        private readonly int _h;

        internal UltimateCanvas(int pWidth, int pHeight)
        {
            _w = pWidth < 4 ? 4 : pWidth;
            _h = pHeight < 4 ? 4 : pHeight;
            _px = new Color32[_w * _h];
        }

        internal int Width { get { return _w; } }

        internal int Height { get { return _h; } }

        internal void Blend(int pX, int pY, float pR, float pG, float pB, float pA)
        {
            if (pX < 0 || pY < 0 || pX >= _w || pY >= _h) return;
            float sa = pA < 0f ? 0f : (pA > 1f ? 1f : pA);
            if (sa <= 0.002f) return;

            int i = pY * _w + pX;
            Color32 dst = _px[i];
            float da = dst.a / 255f;
            float oa = sa + da * (1f - sa);
            if (oa <= 0.0001f) return;
            float k = da * (1f - sa);
            _px[i] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt((pR * sa + (dst.r / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((pG * sa + (dst.g / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((pB * sa + (dst.b / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(oa * 255f), 0, 255));
        }

        internal void Disc(float pCx, float pCy, float pRx, float pRy,
            float pR, float pG, float pB, float pA)
        {
            if (pRx <= 0.01f || pRy <= 0.01f) return;
            int x0 = Mathf.FloorToInt(pCx - pRx - 1f);
            int x1 = Mathf.CeilToInt(pCx + pRx + 1f);
            int y0 = Mathf.FloorToInt(pCy - pRy - 1f);
            int y1 = Mathf.CeilToInt(pCy + pRy + 1f);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - pCx) / pRx;
                    float dy = (y + 0.5f - pCy) / pRy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d >= 1f) continue;
                    float edge = Mathf.Clamp01((1f - d) * Mathf.Min(pRx, pRy) * 0.5f);
                    Blend(x, y, pR, pG, pB, pA * Mathf.Min(1f, edge));
                }
            }
        }

        internal void Ring(float pCx, float pCy, float pRadius, float pThick,
            float pR, float pG, float pB, float pA)
        {
            float outer = pRadius + pThick * 0.5f;
            float inner = pRadius - pThick * 0.5f;
            int x0 = Mathf.FloorToInt(pCx - outer - 1f);
            int x1 = Mathf.CeilToInt(pCx + outer + 1f);
            int y0 = Mathf.FloorToInt(pCy - outer - 1f);
            int y1 = Mathf.CeilToInt(pCy + outer + 1f);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - pCx;
                    float dy = y + 0.5f - pCy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > outer || d < inner) continue;
                    float t = pThick <= 0.01f ? 0f : (d - inner) / pThick;
                    float a = Mathf.Sin(t * Mathf.PI);
                    Blend(x, y, pR, pG, pB, pA * a);
                }
            }
        }

        internal void Arc(float pCx, float pCy, float pRadius, float pThick,
            float pStartDeg, float pSweepDeg, float pR, float pG, float pB, float pA)
        {
            float start = pStartDeg * Mathf.Deg2Rad;
            float sweep = pSweepDeg * Mathf.Deg2Rad;
            float outer = pRadius + pThick * 0.5f;
            int x0 = Mathf.FloorToInt(pCx - outer - 1f);
            int x1 = Mathf.CeilToInt(pCx + outer + 1f);
            int y0 = Mathf.FloorToInt(pCy - outer - 1f);
            int y1 = Mathf.CeilToInt(pCy + outer + 1f);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - pCx;
                    float dy = y + 0.5f - pCy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float inner = pRadius - pThick * 0.5f;
                    if (d > outer || d < inner) continue;
                    float ang = Mathf.Atan2(dy, dx) - start;
                    while (ang < 0f) ang += Mathf.PI * 2f;
                    while (ang >= Mathf.PI * 2f) ang -= Mathf.PI * 2f;
                    if (ang > sweep) continue;
                    float t = pThick <= 0.01f ? 0f : (d - inner) / pThick;
                    float a = Mathf.Sin(t * Mathf.PI);
                    float ends = Mathf.Clamp01(Mathf.Min(ang, sweep - ang) / Mathf.Max(0.001f, sweep * 0.16f));
                    Blend(x, y, pR, pG, pB, pA * a * ends);
                }
            }
        }

        internal void Line(float pX0, float pY0, float pX1, float pY1, float pWidth,
            float pR, float pG, float pB, float pA)
        {
            float dx = pX1 - pX0;
            float dy = pY1 - pY0;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.001f) return;
            float half = pWidth * 0.5f;
            int x0 = Mathf.FloorToInt(Mathf.Min(pX0, pX1) - half - 1f);
            int x1 = Mathf.CeilToInt(Mathf.Max(pX0, pX1) + half + 1f);
            int y0 = Mathf.FloorToInt(Mathf.Min(pY0, pY1) - half - 1f);
            int y1 = Mathf.CeilToInt(Mathf.Max(pY0, pY1) + half + 1f);
            float nx = -dy / len;
            float ny = dx / len;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f - pX0;
                    float py = y + 0.5f - pY0;
                    float along = (px * dx + py * dy) / len;
                    if (along < -half || along > len + half) continue;
                    float side = px * nx + py * ny;
                    float d = Mathf.Abs(side);
                    if (d > half) continue;
                    float a = half <= 0.01f ? 1f : 1f - d / half;
                    Blend(x, y, pR, pG, pB, pA * Mathf.Clamp01(a * 1.4f));
                }
            }
        }

        internal void Glow(float pCx, float pCy, float pRadius,
            float pR, float pG, float pB, float pA)
        {
            if (pRadius <= 0.01f) return;
            int x0 = Mathf.FloorToInt(pCx - pRadius - 1f);
            int x1 = Mathf.CeilToInt(pCx + pRadius + 1f);
            int y0 = Mathf.FloorToInt(pCy - pRadius - 1f);
            int y1 = Mathf.CeilToInt(pCy + pRadius + 1f);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - pCx;
                    float dy = y + 0.5f - pCy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / pRadius;
                    if (d >= 1f) continue;
                    float a = 1f - d;
                    Blend(x, y, pR, pG, pB, pA * a * a * a);
                }
            }
        }

        internal void Star(float pCx, float pCy, float pRadius, int pSpikes, float pInner,
            float pR, float pG, float pB, float pA)
        {
            if (pSpikes < 3) pSpikes = 3;
            for (int i = 0; i < pSpikes; i++)
            {
                float ang = (Mathf.PI * 2f / pSpikes) * i - Mathf.PI * 0.5f;
                float ang2 = ang + Mathf.PI / pSpikes;
                Line(pCx + Mathf.Cos(ang) * pInner, pCy + Mathf.Sin(ang) * pInner,
                    pCx + Mathf.Cos(ang) * pRadius, pCy + Mathf.Sin(ang) * pRadius,
                    1.2f, pR, pG, pB, pA);
                float mid = i + 0.5f;
                float a3 = (Mathf.PI * 2f / pSpikes) * mid - Mathf.PI * 0.5f;
                Line(pCx + Mathf.Cos(a3) * pInner * 0.4f, pCy + Mathf.Sin(a3) * pInner * 0.4f,
                    pCx + Mathf.Cos(ang2) * pInner, pCy + Mathf.Sin(ang2) * pInner,
                    0.7f, pR, pG, pB, pA * 0.5f);
            }
        }

        internal void Shade(float pCx, float pCy, float pRx, float pRy,
            float pTop, float pBottom, float pAlpha)
        {
            int y0 = Mathf.FloorToInt(pCy - pRy);
            int y1 = Mathf.CeilToInt(pCy + pRy);
            for (int y = y0; y <= y1; y++)
            {
                float t = Mathf.InverseLerp(pCy - pRy, pCy + pRy, y);
                float v = Mathf.Lerp(pTop, pBottom, 1f - t);
                int x0 = Mathf.FloorToInt(pCx - pRx);
                int x1 = Mathf.CeilToInt(pCx + pRx);
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - pCx) / pRx;
                    float dy = (y + 0.5f - pCy) / pRy;
                    if (dx * dx + dy * dy >= 1f) continue;
                    Blend(x, y, v, v, v, pAlpha);
                }
            }
        }

        internal Sprite ToSprite(float pPivotX, float pPivotY)
        {
            var tex = new Texture2D(_w, _h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(_px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, _w, _h), new Vector2(pPivotX, pPivotY),
                _h, 0, SpriteMeshType.FullRect);
        }
    }

    internal static class UltimateFxHost
    {
        internal const int OrderGround = 30004;
        internal const int OrderShadow = 30006;
        internal const int OrderMid = 30009;
        internal const int OrderNear = 30012;
        internal const int OrderFront = 30015;
        internal const int OrderTop = 30017;

        internal const float GlobalScale = 2.05f;
        internal const float AlphaBoost = 1.18f;

        /// <summary>
        /// 演出放大倍率：随境界五档阶梯递增（档位 0 凡境 … 4 登神，与机制档位对齐）。
        /// 只控制视觉体量、不参与结算；登神档也仅温和放大，演出仍收在舞台内。
        /// </summary>
        private static readonly float[] ScaleByBand = { 1.00f, 1.06f, 1.12f, 1.18f, 1.28f };

        internal static float ScaleForTier(int pTier)
        {
            int band = pTier >= 13 ? 4 : pTier >= 11 ? 3 : pTier >= 9 ? 2 : pTier >= 6 ? 1 : 0;
            return ScaleByBand[band];
        }

        private static Transform _root;
        private static int _layer = int.MinValue;

        internal static Transform Root()
        {
            if (_root != null) return _root;
            var go = new GameObject("GeneUltimateFxRoot");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _root = go.transform;
            return _root;
        }

        internal static GameObject NewGroup(string pName)
        {
            var go = new GameObject(pName);
            go.transform.SetParent(Root(), false);
            return go;
        }

        internal static SpriteRenderer Add(GameObject pGroup, string pName, int pOrder)
        {
            var item = new GameObject(pName);
            item.transform.SetParent(pGroup.transform, false);
            var sr = item.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = Layer();
            sr.sortingOrder = pOrder;
            sr.enabled = false;
            return sr;
        }

        internal static void Place(SpriteRenderer pSr, Vector2 pPos, float pW, float pH,
            float pRot, float pAlpha)
        {
            if (pSr == null) return;
            Transform tr = pSr.transform;
            tr.position = new Vector3(pPos.x, pPos.y, 0f);
            tr.localRotation = Quaternion.Euler(0f, 0f, pRot);
            float kx = 1f;
            if (pSr.sprite != null)
            {
                float sw = pSr.sprite.rect.width;
                float sh = pSr.sprite.rect.height;
                if (sw > 0.01f && sh > 0.01f) kx = sh / sw;
            }
            tr.localScale = new Vector3(Mathf.Max(0.001f, pW * kx * GlobalScale),
                Mathf.Max(0.001f, pH * GlobalScale), 1f);
            Color c = pSr.color;
            c.a = Mathf.Clamp01(pAlpha * AlphaBoost);
            pSr.color = c;
            if (!pSr.enabled) pSr.enabled = true;
        }

        internal static void Hide(SpriteRenderer pSr)
        {
            if (pSr != null && pSr.enabled) pSr.enabled = false;
        }

        internal static void Kill(GameObject pGo)
        {
            if (pGo != null) UnityEngine.Object.Destroy(pGo);
        }

        internal static float Hash01(int pValue)
        {
            unchecked
            {
                uint x = (uint)pValue * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                x *= 3266489917u;
                x ^= x >> 16;
                return (x & 0xFFFFFF) / 16777215f;
            }
        }

        internal static float EaseOut(float t)
        {
            t = Mathf.Clamp01(t);
            return 1f - (1f - t) * (1f - t);
        }

        internal static float EaseIn(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t;
        }

        internal static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        internal static float Pulse(float pAge, float pHz)
        {
            return 0.5f + 0.5f * Mathf.Sin(pAge * pHz * Mathf.PI * 2f);
        }

        private static int Layer()
        {
            if (_layer != int.MinValue) return _layer;
            int id = -1;
            try
            {
                if (World.world != null)
                {
                    var wr = World.world.GetComponent<SpriteRenderer>();
                    if (wr != null) id = wr.sortingLayerID;
                }
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (id < 0) id = SortingLayer.NameToID("MapOverlay");
            if (!SortingLayer.IsValid(id)) id = SortingLayer.NameToID("Objects");
            if (!SortingLayer.IsValid(id)) id = 0;
            _layer = id;
            return id;
        }
    }
}
