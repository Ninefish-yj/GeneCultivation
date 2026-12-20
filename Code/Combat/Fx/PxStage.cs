using System;
using System.Collections.Generic;
using UnityEngine;

// 移植特效的运行时宿主：把 PxFrame 贴成世界精灵，逐帧上传。
// 像素层本身仍归 MIT 上游（© 2026 Patch、© 2026 Hugo Duprez），本文件只做 Unity 侧投递，不含上游算法。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 一层在跑的像素特效：自己一张 PxFrame / PxSprite / GameObject，按 120Hz 细分推进，
    /// 每帧 Composite 到字节缓冲 → 色相旋转 → 乘透明度 → SetPixels32/Apply。
    /// 时间以「施法帧 t=0」为锚：延时未到不推进、不显示。
    /// </summary>
    internal sealed class PxLayerView
    {
        private const float SubStepHz = 120f;
        private const int MaxSubSteps = 24;

        private readonly PxEffectMeta _meta;
        private readonly PxFrame _frame;
        private readonly PxPainter _painter;
        private readonly PxSprite _sprite;
        private readonly IPxEffect _fx;
        private readonly byte[] _rgba;
        private readonly GameObject _go;
        private readonly SpriteRenderer _sr;
        private readonly float _hue;
        private readonly float _alpha;
        private readonly float _life;
        private readonly float _delay;
        private float _t;
        // 跟随单位（可空）：非空时每帧把贴图锚点重新对到该单位当前位置，偏移量按起播时的相对位移保持不变，
        // 这样施法者/目标被姿态轨推动（move_jump_offset/跳跃）时，特效跟着真单位走而不是钉死在起播点。
        private readonly Actor _follow;
        private readonly Vector2 _followOff;
        private Vector2 _followLast;

        /// <summary>技巧主演出层：舞台满员时优先挤掉被动常驻层，自己不被挤。</summary>
        internal readonly bool HighPriority;

        internal PxLayerView(string pEffectId, Vector2 pPos, float pWorldTiles,
            float pHue, float pAlpha, float pDelay, float pLifeOverride, int pOrder, bool pGroundAlign,
            bool pHighPriority, Actor pFollow = null)
        {
            HighPriority = pHighPriority;
            _meta = PxEffects.MetaOf(pEffectId);
            if (_meta == null) throw new ArgumentException("unknown px effect: " + pEffectId);
            _fx = PxEffects.Create(pEffectId);
            _frame = new PxFrame(_meta.W, _meta.H);
            _painter = new PxPainter(_frame);
            // 贴地类：把画布地面线（meta.Oy，图片行号自顶往下数）对齐到锚点，否则图元中心对齐会让整片特效浮到人头顶上。
            // Sprite pivot 的 y 自底往上量，所以是 1 - Oy/H；写成 Oy/H 会把图元整体沉到锚点下方约 2.5 格。
            float pivotY = pGroundAlign && _meta.H > 0
                ? Mathf.Clamp01(1f - (float)_meta.Oy / _meta.H)
                : 0.5f;
            _sprite = new PxSprite(_frame, 1f, pivotY);
            _rgba = new byte[_meta.W * _meta.H * 4];
            _hue = pHue;
            _alpha = Mathf.Clamp01(pAlpha);
            _delay = Mathf.Max(0f, pDelay);
            _life = pLifeOverride > 0f ? pLifeOverride : _meta.Duration;

            _follow = pFollow;
            _followLast = pFollow != null ? FxAnchors.Of(pFollow, pPos) : pPos;
            _followOff = pPos - _followLast;

            _go = new GameObject("pxfx_" + pEffectId);
            Code.Core.Safe.Run("PxStage", () => { _go.transform.SetParent(PxStage.Root, false); });
            _go.transform.position = new Vector3(pPos.x, pPos.y, 0f);
            float ppu = Mathf.Max(1f, _sprite.Sprite.pixelsPerUnit);
            float ls = Mathf.Max(0.0001f, pWorldTiles) * ppu / Mathf.Max(1f, _meta.W);
            _go.transform.localScale = new Vector3(ls, ls, 1f);

            _sr = _go.AddComponent<SpriteRenderer>();
            _sr.sprite = _sprite.Sprite;
            // 像素层出的是直通 RGBA（Composite(bg=None) 已把辉光折进 alpha），要按 alpha 混合上屏，
            // 与离线预览的 PxBackdrop.Blend 同口径；用加色材质会把炭黑焦土、轮廓等暗部整块吞掉，
            // 只剩亮芯，看着就是"残缺"。
            Material mat = CombatFxCore.NormalMaterial;
            if (mat == null) mat = CombatFxCore.AdditiveMaterial;
            if (mat != null) _sr.sharedMaterial = mat;
            int layerId = CombatFxCore.ScreenLayerId;
            _sr.sortingLayerID = layerId >= 0 ? layerId : 0;
            _sr.sortingOrder = pOrder;
            _sr.enabled = false;
        }

        internal bool Done
        {
            get { return _t >= _delay + _life; }
        }

        internal void Tick(float pDt)
        {
            float dt = Mathf.Max(0f, pDt);
            _t += dt;
            if (_follow != null && _go != null)
            {
                Vector2 a = FxAnchors.Of(_follow, _followLast);
                _followLast = a;
                _go.transform.position = new Vector3(a.x + _followOff.x, a.y + _followOff.y, 0f);
            }
            if (_t < _delay) return;
            if (!_sr.enabled) _sr.enabled = true;

            // 动画推进量与寿命共用同一个时钟：扣掉 delay 之前的部分后，按全量 dt 推进（120Hz 细分）。
            // 不能把动画步长另行封顶：高速档 / 掉帧时一帧 dt 可到 0.2s，动画被封顶就会比寿命慢数倍，
            // 寿命先到被拆掉 → 演到一半提前收场（看起来就是"残缺、和预览对不上"）。
            float adv = Mathf.Min(dt, _t - _delay);
            int sub = Mathf.Max(1, Mathf.CeilToInt(adv * SubStepHz - 1e-6f));
            if (sub > MaxSubSteps) sub = MaxSubSteps;
            float subDt = adv / sub;
            for (int i = 0; i < sub; i++) _fx.Update(subDt);

            _frame.Clear();
            _painter.Reset();
            _painter.Place(_meta.Ox, _meta.Oy);
            _fx.DrawBack(_painter);
            _fx.Draw(_painter);
            _frame.Composite(_rgba, PxColor.None);

            if (_hue != 0f || _alpha < 1f) PxTint.Apply(_rgba, _hue, _alpha);
            _sprite.UploadRgba(_rgba);
        }

        internal void Dispose()
        {
            Code.Core.Safe.Run("PxStage", () => { _sprite.Dispose(); });
            Code.Core.Safe.Run("PxStage", () => { if (_go != null) UnityEngine.Object.Destroy(_go); });
        }
    }

    /// <summary>色相旋转 + 透明度：只动 RGB 的色相与整体 A，不碰亮度结构（保留上游调色板的明暗阶）。</summary>
    internal static class PxTint
    {
        internal static void Apply(byte[] pRgba, float pHueDeg, float pAlpha)
        {
            if (pRgba == null) return;
            bool rotate = pHueDeg != 0f;
            float hShift = pHueDeg / 360f;
            for (int i = 0; i < pRgba.Length; i += 4)
            {
                byte a = pRgba[i + 3];
                if (a == 0 && pRgba[i] == 0 && pRgba[i + 1] == 0 && pRgba[i + 2] == 0) continue;
                if (rotate)
                {
                    float r = pRgba[i] / 255f, g = pRgba[i + 1] / 255f, b = pRgba[i + 2] / 255f;
                    float h, s, v;
                    RgbToHsv(r, g, b, out h, out s, out v);
                    h += hShift;
                    h -= (float)Math.Floor(h);
                    HsvToRgb(h, s, v, out r, out g, out b);
                    pRgba[i] = ToByte(r);
                    pRgba[i + 1] = ToByte(g);
                    pRgba[i + 2] = ToByte(b);
                }
                if (pAlpha < 1f) pRgba[i + 3] = ToByte(a * pAlpha / 255f);
            }
        }

        private static byte ToByte(float p01)
        {
            int v = (int)Math.Round(Mathf.Clamp01(p01) * 255f);
            if (v < 0) v = 0;
            if (v > 255) v = 255;
            return (byte)v;
        }

        private static void RgbToHsv(float r, float g, float b, out float h, out float s, out float v)
        {
            float max = Mathf.Max(r, Mathf.Max(g, b));
            float min = Mathf.Min(r, Mathf.Min(g, b));
            v = max;
            float d = max - min;
            s = max <= 0f ? 0f : d / max;
            if (d <= 0f) { h = 0f; return; }
            if (max == r) h = ((g - b) / d) % 6f;
            else if (max == g) h = (b - r) / d + 2f;
            else h = (r - g) / d + 4f;
            h /= 6f;
            if (h < 0f) h += 1f;
        }

        private static void HsvToRgb(float h, float s, float v, out float r, out float g, out float b)
        {
            if (s <= 0f) { r = g = b = v; return; }
            float hh = (h - (float)Math.Floor(h)) * 6f;
            int i = (int)Math.Floor(hh);
            float f = hh - i;
            float p = v * (1f - s);
            float q = v * (1f - s * f);
            float t = v * (1f - s * (1f - f));
            switch (i % 6)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                default: r = v; g = p; b = q; break;
            }
        }
    }

    /// <summary>
    /// 像素演出的统一舞台：一层列表 + 一个根节点 + 预算。
    /// 由 CombatFxFramePatch 的既有帧拍驱动（与 AbilitySystemManager.Tick 同一处），不自己起轮询。
    /// </summary>
    public static class PxStage
    {
        /// <summary>
        /// 同时最多在跑的像素层数。手机端每层是一张独立 Texture2D 且每帧整张上传，
        /// 24 层是原定上限；1.5.9 一度抬到 48，复核时按移动端显存/内存口径收回 24——
        /// 预算不够时不再靠抬上限，改为让技巧主演出挤掉被动层。
        /// </summary>
        public const int MaxLive = 24;

        private static readonly List<PxLayerView> Live = new List<PxLayerView>(MaxLive);
        private static Transform _root;
        private static MapBox _boundWorld;

        /// <summary>排障统计：历史峰值 / 挤掉被动层次数 / 满员丢弃次数（写进 breadcrumb 的 frame 行）。</summary>
        public static int PeakCount;
        public static int EvictCount;
        public static int DropCount;

        internal static Transform Root
        {
            get
            {
                if (_root == null)
                {
                    GameObject go = new GameObject("GeneCultivationPxStage");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    _root = go.transform;
                }
                return _root;
            }
        }

        public static int LiveCount { get { return Live.Count; } }

        /// <summary>世界尺寸换算口径：32 个特效像素 = 1 格，再乘层缩放。</summary>
        internal static float WorldTilesOf(PxEffectMeta pMeta, float pScale)
        {
            if (pMeta == null) return 1f;
            return Mathf.Max(0.4f, pMeta.W / 32f * Mathf.Max(0.05f, pScale));
        }

        /// <summary>起一层。特效 id 未注册直接返回 false（调用方负责回退，不抛）。</summary>
        public static bool Play(string pEffectId, Vector2 pPos, float pScale, float pHue, float pAlpha,
            float pDelay, float pLifeOverride, int pOrder, bool? pGroundAlign = null, bool pHighPriority = false,
            Actor pFollow = null)
        {
            PxEffectMeta meta = PxEffects.MetaOf(pEffectId);
            if (meta == null) return false;
            if (!IsFinite(pPos) || float.IsNaN(pScale) || float.IsInfinity(pScale)) return false;
            if (Live.Count >= MaxLive)
            {
                // 高优先级（技巧主演出）满员时挤掉最早的一层低优先级（被动常驻/命中反馈），
                // 否则大混战里被动层占满预算，技巧只能起一部分层或整条退回旧图元 → 看着"残缺"。
                if (!pHighPriority) return false;
                int victim = -1;
                for (int i = 0; i < Live.Count; i++)
                {
                    if (Live[i] != null && !Live[i].HighPriority) { victim = i; break; }
                }
                if (victim < 0) { DropCount++; return false; }
                Code.Core.Safe.Run("PxStage", () => { Live[victim].Dispose(); });
                Live.RemoveAt(victim);
                EvictCount++;
            }
            // 不指定就按特效自带的背景口径：地面类贴地，天空类居中。
            bool groundAlign = pGroundAlign ?? string.Equals(meta.Bg, "ground", StringComparison.Ordinal);
            try
            {
                var view = new PxLayerView(pEffectId, pPos, WorldTilesOf(meta, pScale),
                    pHue, pAlpha, pDelay, pLifeOverride, pOrder, groundAlign, pHighPriority, pFollow);
                Live.Add(view);
                if (Live.Count > PeakCount) PeakCount = Live.Count;
                return true;
            }
            catch (Exception ex)
            {
                Code.Core.Safe.Report("PxStage", ex);
                return false;
            }
        }

        public static void Tick(float pDt)
        {
            MapBox world = World.world;
            if (!ReferenceEquals(world, _boundWorld))
            {
                _boundWorld = world;
                Clear();
            }
            if (pDt <= 0f || float.IsNaN(pDt) || float.IsInfinity(pDt) || Live.Count == 0) return;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                PxLayerView v = Live[i];
                if (v == null) { Live.RemoveAt(i); continue; }
                try { v.Tick(pDt); }
                catch (Exception ex)
                {
                    Code.Core.Safe.Report("PxStage", ex);
                    v.Dispose();
                    Live.RemoveAt(i);
                    continue;
                }
                if (v.Done)
                {
                    v.Dispose();
                    Live.RemoveAt(i);
                }
            }
        }

        private static bool IsFinite(Vector2 p)
        {
            return !float.IsNaN(p.x) && !float.IsNaN(p.y) && !float.IsInfinity(p.x) && !float.IsInfinity(p.y);
        }

        public static void Clear()
        {
            for (int i = 0; i < Live.Count; i++)
            {
                Code.Core.Safe.Run("PxStage", () => { if (Live[i] != null) Live[i].Dispose(); });
            }
            Live.Clear();
        }
    }
}
