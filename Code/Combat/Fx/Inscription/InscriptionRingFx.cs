using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Combat.Fx.Inscription
{
    /// <summary>
    /// 领域法阵双层字环演出（#453）：外环小篆铭文、内环卢恩，离线位图逐字摆环。
    /// 独立 Root + 整棵销毁范式（同 DharmaFx），不走 CombatFxParticle 复用池，避免回池子节点残留。
    /// 几何/透明度口径对齐离线样板 seal-circle-preview；缺字位图跳过，不造伪篆、不以纹饰凑位。
    /// </summary>
    public static class InscriptionRingFx
    {
        private sealed class Show
        {
            public Vector2 Anchor;
            public float Age;
            public float Life;
            public float Radius;
            public GameObject Root;
            public Node[] Nodes;
        }

        private sealed class Node
        {
            public SpriteRenderer SR;
            public InscriptionRingLayout.RingChar Layout;
            public Color BaseColor;
            /// <summary>目标世界边长（按环上字距推算，保证不叠字）。</summary>
            public float TargetWorld;
            /// <summary>位图原始世界边长（由 sprite bounds 决定，随贴图 ppu 变化）。</summary>
            public float SpriteWorld;
        }

        private static readonly List<Show> _shows = new List<Show>(2);
        private static Transform _root;
        private static int _groundLayer = int.MinValue;

        /// <summary>外环字边长占环上字距的比例（0.74 ≈ 留 1/4 字距，避免叠字）。</summary>
        private const float GlyphSpacingFill = 0.74f;
        /// <summary>外环字边长上限：法阵半径的 14%。</summary>
        private const float OuterGlyphMaxRatio = 0.14f;
        /// <summary>内环卢恩边长上限：法阵半径的 11%。</summary>
        private const float InnerGlyphMaxRatio = 0.11f;
        /// <summary>外环自转角速度（rad/s）。</summary>
        private const float OuterSpin = 0.18f;
        /// <summary>内环反向自转角速度倍率。</summary>
        private const float InnerSpinMul = 0.7f;
        /// <summary>淡入时长。</summary>
        private const float FadeIn = 0.55f;

        private static readonly Color InnerColor = new Color(230f / 255f, 220f / 255f, 255f / 255f);

        public static int LiveCount { get { return _shows.Count; } }

        /// <summary>在 pos 处挂一条铭文字环；entry 为 null 或无可用字位图时不产出。</summary>
        public static void Spawn(Vector2 pPos, InscriptionEntry pEntry, Color pColor, float pRadius, float pLife)
        {
            if (pEntry == null || pLife <= 0f || pRadius <= 0f) return;

            var show = new Show
            {
                Anchor = pPos,
                Age = 0f,
                Life = pLife,
                Radius = pRadius
            };
            if (!Build(show, pEntry, pColor)) return;
            _shows.Add(show);
        }

        private static bool Build(Show pShow, InscriptionEntry pEntry, Color pColor)
        {
            var go = new GameObject("GeneInscriptionShow");
            go.transform.SetParent(EnsureRoot(), false);
            pShow.Root = go;
            var nodes = new List<Node>();

            var outer = InscriptionRingLayout.Outer(pEntry.Zh);
            float outerTarget = GlyphTarget(pShow.Radius, InscriptionRingLayout.OuterRadiusRatio, outer.Count, OuterGlyphMaxRatio);
            foreach (var gc in outer)
            {
                Sprite sp = SealGlyphCache.Seal(gc.Char);
                if (sp == null) continue;
                SpriteRenderer sr = NewSR(pShow.Root.transform,
                    "seal" + nodes.Count, 30004 + nodes.Count % 8);
                sr.sprite = sp;
                nodes.Add(new Node
                {
                    SR = sr,
                    Layout = gc,
                    BaseColor = pColor,
                    TargetWorld = outerTarget,
                    SpriteWorld = SpriteWorldSize(sp)
                });
            }

            var inner = InscriptionRingLayout.Inner(pEntry.Runes);
            float innerTarget = GlyphTarget(pShow.Radius, InscriptionRingLayout.InnerRadiusRatio, inner.Count, InnerGlyphMaxRatio);
            foreach (var gc in inner)
            {
                Sprite sp = SealGlyphCache.Rune(gc.Char);
                if (sp == null) continue;
                SpriteRenderer sr = NewSR(pShow.Root.transform,
                    "rune" + nodes.Count, 30012 + nodes.Count % 8);
                sr.sprite = sp;
                nodes.Add(new Node
                {
                    SR = sr,
                    Layout = gc,
                    BaseColor = InnerColor,
                    TargetWorld = innerTarget,
                    SpriteWorld = SpriteWorldSize(sp)
                });
            }

            if (nodes.Count == 0)
            {
                Object.Destroy(pShow.Root);
                pShow.Root = null;
                return false;
            }

            pShow.Nodes = nodes.ToArray();
            return true;
        }

        public static void Tick(float pDt)
        {
            if (_shows.Count == 0) return;
            for (int i = _shows.Count - 1; i >= 0; i--)
            {
                Show s = _shows[i];
                s.Age += pDt;
                if (s.Age >= s.Life)
                {
                    if (s.Root != null) Object.Destroy(s.Root);
                    _shows.RemoveAt(i);
                    continue;
                }
                Place(s);
            }
        }

        private static void Place(Show pShow)
        {
            if (pShow.Root == null || pShow.Nodes == null) return;

            float alpha = Envelope(pShow.Age, pShow.Life);
            if (alpha <= 0.001f) return;

            float outerAngle = pShow.Age * OuterSpin;
            float innerAngle = -outerAngle * InnerSpinMul;
            Vector2 anchor = pShow.Anchor;
            float r = pShow.Radius;

            for (int i = 0; i < pShow.Nodes.Length; i++)
            {
                Node n = pShow.Nodes[i];
                if (n.SR == null) continue;

                float spin = n.Layout.Rune ? innerAngle : outerAngle;
                float a = n.Layout.Angle + spin;
                Vector2 pos = anchor + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (r * n.Layout.RadiusRatio);
                float rotDeg = (a + Mathf.PI / 2f) * Mathf.Rad2Deg;
                // 用目标世界边长 / 位图原始世界边长换算缩放；此前把"相对半径比"直接当缩放用，
                // 位图 ppu 偏大时字会被放大到互相压叠。
                float scale = n.TargetWorld / Mathf.Max(0.0001f, n.SpriteWorld);
                scale *= n.Layout.Scale;

                Transform tr = n.SR.transform;
                tr.position = new Vector3(pos.x, pos.y, 0f);
                tr.localRotation = Quaternion.Euler(0f, 0f, rotDeg);
                tr.localScale = new Vector3(Mathf.Max(0.001f, scale), Mathf.Max(0.001f, scale), 1f);

                Color c = n.BaseColor;
                c.a = Mathf.Clamp01(n.Layout.Alpha * alpha);
                n.SR.color = c;
                if (!n.SR.enabled) n.SR.enabled = true;
            }
        }

        /// <summary>按环上字距推算单字目标世界边长；字少时也被半径上限卡住，避免大字压环。</summary>
        private static float GlyphTarget(float pRadius, float pRadiusRatio, int pCount, float pMaxRatio)
        {
            float cap = Mathf.Max(0.03f, pRadius * pMaxRatio);
            if (pCount <= 0) return cap * 0.5f;
            float spacing = 2f * Mathf.PI * Mathf.Max(0.01f, pRadius * pRadiusRatio) / pCount;
            return Mathf.Clamp(spacing * GlyphSpacingFill, 0.025f, cap);
        }

        /// <summary>位图原始世界边长（sprite bounds 已含 ppu 换算）。</summary>
        private static float SpriteWorldSize(Sprite pSprite)
        {
            if (pSprite == null) return 1f;
            Vector3 size = pSprite.bounds.size;
            float s = Mathf.Max(size.x, size.y);
            return s > 0.0001f ? s : 1f;
        }

        private static float Envelope(float pAge, float pLife)
        {
            if (pAge <= 0f || pAge >= pLife) return 0f;
            float rise = pAge >= FadeIn ? 1f : pAge / FadeIn;
            float tail = Mathf.Min(1f, (pLife - pAge) / FadeIn);
            return Mathf.Clamp01(rise) * Mathf.Clamp01(tail);
        }

        public static void Clear()
        {
            for (int i = 0; i < _shows.Count; i++)
            {
                if (_shows[i].Root != null) Object.Destroy(_shows[i].Root);
            }
            _shows.Clear();
        }

        private static Transform EnsureRoot()
        {
            if (_root != null) return _root;
            var go = new GameObject("GeneInscriptionRoot");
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
