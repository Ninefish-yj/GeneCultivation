// ============================================================
// 超神·法相驱动（v1.0.7）
//
// 13 阶成道瞬间演一次，约 5.4 秒：
//   0.0s  脚下先亮一圈金光，腰间金穗垂落
//   0.0~1.5s  灰白长袍从地里撑起（躯干 scale 0.22 → 1.0，底边贴地）
//   0.3~1.8s  12 条布幅自腰部依次甩开成扇形，各自轻摆
//   1.5~3.8s  悬停：光核脉动、金穗微晃
//   3.8~5.4s  整体淡出并轻微放大，像化进星空
//
// 与领域星云的分工：本层是一次性演出，不常驻、不扫描、不占名额；
// 结束即销毁 GameObject（贴图缓存留着，下次复用）。
// ============================================================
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

        /// <summary>当前正在演出的法相数量（调试只读）。</summary>
        public static int LiveCount { get { return _shows.Count; } }

        // ---------------------------------------------------------- 触发 --

        /// <summary>13 阶成道：在单位脚下立一尊法相。重复调用不会叠两层。</summary>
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

        // ---------------------------------------------------------- 驱动 --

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

            // 中心缓慢跟随主人（0.8 秒时间常数）：成道后若走开，法相不跟着瞬移
            if (pShow.Actor != null && pShow.Actor.isAlive())
            {
                float follow = 1f - Mathf.Exp(-pDt * 1.2f);
                pShow.Anchor = Vector2.Lerp(pShow.Anchor, pShow.Actor.current_position, follow);
            }

            float grow = DharmaFigure.Grow(age);
            float expand = DharmaFigure.Expand(age);
            Vector2 anchor = pShow.Anchor;

            // 脚下积光：从 0 撑到 9 格，随整体一起淡
            if (pShow.Glow != null)
            {
                float gs = 9f * Mathf.Clamp01(age / 1.2f) * expand;
                Place(pShow.Glow, anchor, gs, 0f, 0.30f * alpha);
            }

            // 躯干：底边踩在腰线上，从 0.22 倍撑到满
            if (pShow.Torso != null)
            {
                float h = DharmaFigure.Height * grow * expand;
                // 贴图 256×384：宽 = 高 × 0.667；生长时宽度也跟着收，避免"先变宽再长高"
                float w = h * 0.667f;
                PlaceSized(pShow.Torso, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow),
                    w, h, 0f, alpha);
            }

            // 裙底：一层钟形布，让 12 条飘带之间不是空架子
            if (pShow.Skirt != null)
            {
                // 裙底跟着躯干一起长，不能先长裙后长人
                float h = DharmaFigure.RibbonLength * 1.02f * grow * expand;
                // 贴图宽 0.5 单位：scale.x = 18 就是 9 格宽
                PlaceSized(pShow.Skirt, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow),
                    18f, h, 0f, 0.94f * alpha);
            }

            // 飘带：扇形依次甩开，各自轻摆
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

            // 金穗：从腰带垂下，整体微摆
            if (pShow.Tassel != null)
            {
                float k = Mathf.Clamp01(age / 0.9f);
                float len = 7f * k * expand;
                float rot = DharmaFigure.TasselAngle(age);
                PlaceSized(pShow.Tassel, anchor + new Vector2(0f, DharmaFigure.WaistHeight * grow - 0.2f),
                    4f, len, rot, 0.95f * alpha);
            }

            // 光核：胸口，随脉动胀缩
            if (pShow.Core != null)
            {
                float pulse = DharmaFigure.CorePulse(age);
                float size = 2.6f * pulse * grow * expand;
                Place(pShow.Core, anchor + new Vector2(0f, DharmaFigure.CoreHeight * grow), size,
                    age * 8f, pulse * alpha);
            }

            return true;
        }

        /// <summary>等比摆放（宽度 = 高度）。</summary>
        private static void Place(SpriteRenderer pSR, Vector2 pPos, float pSize, float pRot, float pAlpha)
        {
            PlaceSized(pSR, pPos, pSize, pSize, pRot, pAlpha);
        }

        /// <summary>分别指定宽高（飘带/金穗是非方形贴图，宽度要单独给）。</summary>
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

        // ---------------------------------------------------------- 清场 --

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
