using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public enum FxLayer
    {
        Ground,
        Behind,
        Over,
        Top,
        Cine
    }

    public enum FxBlend
    {
        Auto,
        Normal,
        Additive
    }

    public enum FxAnchor
    {
        Center,
        Head,
        Hand,
        Weapon
    }


    public static partial class CombatFxCore
    {
        public static float MaxWorldTiles => Code.Core.GeneCultivationConfig.EnableRichFx ? 8f : 5f;
        private const int MaxLive = 1500;

        private static int EffectiveMaxLive
        {
            get
            {
                switch (Code.Core.PerfGovernor.Current)
                {
                    case Code.Core.PerfGovernor.Tier.UltraLow: return 150;
                    case Code.Core.PerfGovernor.Tier.Minimal: return 400;
                    case Code.Core.PerfGovernor.Tier.Balanced: return 900;
                    default: return MaxLive;
                }
            }
        }

        public static int BrightnessBudget = 220;
        private static readonly List<CombatFxParticle> _live = new List<CombatFxParticle>();
        private static readonly Stack<CombatFxParticle> _free = new Stack<CombatFxParticle>();
        private static Transform _root;
        private static Material _normal;
        private static Material _additive;
        private static int _layerGround, _layerUnits, _layerTop, _layerScreen;
        private static bool _groundFallbackToUnits;

        public static int Live => _live.Count;

        internal static System.Collections.Generic.IReadOnlyList<CombatFxParticle> LiveParticles => _live;
        public static int FreeCount => _free.Count;

        internal static void ReleaseActorFx(Actor actor)
        {
            if (actor == null) return;
            try
            {
                for (int i = _live.Count - 1; i >= 0; i--)
                {
                    CombatFxParticle p = _live[i];
                    if (p != null && ReferenceEquals(p.FollowActor, actor)) p.Kill();
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatFxCore", e); }
        }

        internal static Material AdditiveMaterial { get { EnsureInit(); return _additive; } }
        internal static Material NormalMaterial { get { EnsureInit(); return _normal; } }

        internal static int ScreenLayerId { get { EnsureInit(); return _layerScreen; } }
        /// <summary>地表层（世界地图层，低于 Objects 单位层）：领域场/地面落点等贴地用。</summary>
        internal static int GroundLayerId { get { EnsureInit(); return _layerGround; } }
        /// <summary>是否没找到低于 Objects 的排序层、地面槽退化到 Objects（需配合 PxRenderLayers.FallbackOrderOf 负 order）。</summary>
        internal static bool GroundFallbackToUnits { get { EnsureInit(); return _groundFallbackToUnits; } }
        /// <summary>单位层（Objects）：真实单位/单位特效所在层。</summary>
        internal static int UnitLayerId { get { EnsureInit(); return _layerUnits; } }

        private static Vector2 AnchorOffset(FxAnchor pAnchor)
        {
            switch (pAnchor)
            {
                case FxAnchor.Head: return new Vector2(0f, 0.28f);
                case FxAnchor.Hand: return new Vector2(0.18f, 0.10f);
                case FxAnchor.Weapon: return new Vector2(0.22f, 0.02f);
                default: return Vector2.zero;
            }
        }

        public static void ScaleFxToWorldWidth(BaseEffect fx, float worldWidth)
        {
            if (fx == null || worldWidth <= 0f) return;
            try
            {
                var sr = fx.GetComponent<SpriteRenderer>();
                if (sr == null || sr.sprite == null) return;
                float frameW = sr.sprite.rect.width;
                float ppu = sr.sprite.pixelsPerUnit;
                if (frameW <= 0f || ppu <= 0f) return;
                float ls = worldWidth * ppu / frameW;
                fx.transform.localScale = new Vector3(ls, ls, 1f);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatFxCore", __safeEx); }
        }

        private static Camera _mainCam;
        private static int _mainCamFrame = -1;

        private static Camera MainCameraCached()
        {
            int f = Time.frameCount;
            if (_mainCamFrame == f && _mainCam != null) return _mainCam;
            _mainCam = Camera.main;
            _mainCamFrame = f;
            return _mainCam;
        }

        public static bool OnScreen(Vector2 at, float pad)        {
            Camera cam = MainCameraCached();
            if (cam == null) return true;
            Vector3 sp = cam.WorldToScreenPoint(new Vector3(at.x, at.y, 0f));
            if (sp.z < 0f) return false;
            float p = pad * 100f;
            return sp.x >= -p && sp.x <= Screen.width + p && sp.y >= -p && sp.y <= Screen.height + p;
        }

        private static void EnsureInit()
        {
            if (_root != null) return;
            GameObject root = new GameObject("GeneCultivationFx");
            UnityEngine.Object.DontDestroyOnLoad(root);
            _root = root.transform;
            Shader sprite = Shader.Find("Sprites/Default");
            _normal = sprite != null ? new Material(sprite) : null;
            Shader additive = Shader.Find("Particles/Additive");
            if (additive == null) additive = Shader.Find("Legacy Shaders/Particles/Additive");
            _additive = additive != null ? new Material(additive) : null;

            int worldLayer = -1;
            try
            {
                if (World.world != null)
                {
                    var wr = World.world.GetComponent<SpriteRenderer>();
                    if (wr != null) worldLayer = ValidLayerId(wr.sortingLayerID);
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatFxCore", e); }

            // 只认原版真实存在的排序层（Must exist in SortingLayer.layers）。NameToID 找不到会返回 0，
            // 而 IsValid(0) 可能为 true，直接把层 0 当有效会导致全部特效落默认层/被地形盖住，故不复用它。
            _layerUnits = Layer("Objects");
            if (_layerUnits < 0 && worldLayer >= 0) _layerUnits = worldLayer;
            if (_layerUnits < 0) _layerUnits = FirstUsableLayer();
            if (_layerUnits < 0) _layerUnits = 0;
            int unitValue = LayerValue(_layerUnits);

            _layerTop = Layer("EffectsTop");
            if (_layerTop < 0) _layerTop = worldLayer;
            if (_layerTop < 0) _layerTop = _layerUnits;

            _layerScreen = Layer("MapOverlay");
            if (_layerScreen < 0) _layerScreen = Layer("EffectsTop");
            if (_layerScreen < 0) _layerScreen = _layerUnits;

            // 地面槽：必须严格低于 Objects（单位/树/建筑所在层）。World.world 地图层（反编译 MapLayer.create 复制该层）
            // 就是原版真实地表层；只在其排序值 < Objects 时才用。否则在未列排序层里找低于 Objects 的最上层（优先 world/map/ground/back，
            // 排除 ui/overlay/debug/hud）；都没有才退化到 Objects 并用负 order（见 GroundFallbackToUnits / PxRenderLayers.FallbackOrderOf）。
            int ground = -1;
            if (worldLayer >= 0 && worldLayer != _layerUnits && LayerValue(worldLayer) < unitValue)
                ground = worldLayer;
            if (ground < 0) ground = FindLayerBelow(unitValue, _layerUnits);
            _groundFallbackToUnits = ground < 0;
            _layerGround = _groundFallbackToUnits ? _layerUnits : ground;

            if (_groundFallbackToUnits)
                Code.Core.DSDebug.Warning("[FX层] 未找到低于 Objects 的排序层，地面槽退化到 Objects（Field -220 / UnitGround -200）");
        }

        /// <summary>排序层 ID 是否真实有效（排除 0/默认层伪有效与实际不存在的层）。</summary>
        private static int ValidLayerId(int pId)
        {
            if (pId == 0) return -1;
            try { return SortingLayer.IsValid(pId) ? pId : -1; }
            catch { return -1; }
        }

        private static int LayerValue(int pId)
        {
            if (pId < 0) return int.MinValue;
            try { return SortingLayer.GetLayerValueFromID(pId); }
            catch { return int.MinValue; }
        }

        /// <summary>按原版真实 SortingLayer.layers 列表查找：精确名（忽略大小写）→ 子串，找不到返回 -1（绝不回默认层 0）。</summary>
        private static int Layer(string name)
        {
            try
            {
                var layers = SortingLayer.layers;
                if (layers == null || layers.Length == 0) return -1;
                for (int i = 0; i < layers.Length; i++)
                {
                    if (string.Equals(layers[i].name, name, System.StringComparison.OrdinalIgnoreCase))
                        return ValidLayerId(layers[i].id);
                }
                string want = (name ?? string.Empty).ToLowerInvariant();
                for (int i = 0; i < layers.Length; i++)
                {
                    string ln = (layers[i].name ?? string.Empty).ToLowerInvariant();
                    if (ln.Contains(want)) return ValidLayerId(layers[i].id);
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatFxCore", e); }
            return -1;
        }

        private static int FirstUsableLayer()
        {
            try
            {
                var layers = SortingLayer.layers;
                if (layers == null) return -1;
                for (int i = 0; i < layers.Length; i++)
                {
                    int id = ValidLayerId(layers[i].id);
                    if (id >= 0) return id;
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatFxCore", e); }
            return -1;
        }

        /// <summary>在全部原版排序层里找一个严格低于 Objects（排序值更小）的层作为地表层；找不到返回 -1。</summary>
        private static int FindLayerBelow(int pUnitValue, int pUnitLayerId)
        {
            try
            {
                var layers = SortingLayer.layers;
                if (layers == null) return -1;
                int bestId = -1, bestScore = int.MinValue;
                for (int i = 0; i < layers.Length; i++)
                {
                    int id = ValidLayerId(layers[i].id);
                    if (id < 0 || id == pUnitLayerId) continue;
                    int val = LayerValue(id);
                    if (val >= pUnitValue) continue;
                    string ln = (layers[i].name ?? string.Empty).ToLowerInvariant();
                    if (ln.Contains("overlay") || ln.Contains("ui") || ln.Contains("hud") || ln.Contains("debug")) continue;
                    int score = val;
                    if (ln.Contains("world") || ln.Contains("map") || ln.Contains("ground")) score += 50000;
                    else if (ln.Contains("back")) score += 10000;
                    if (score > bestScore) { bestScore = score; bestId = id; }
                }
                return bestId;
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatFxCore", e); return -1; }
        }

        public static CombatFxParticle Spawn(Sprite[] frames, Vector2 pos, float px, float life, FxLayer layer, int order = 0, bool ignoreBudget = false)
        {
            return frames == null || frames.Length == 0 ? null : Take(frames, pos, px, life, layer, order, ignoreBudget);
        }

        internal static float SampleKeys(float[] keys, float k)
        {
            if (keys == null || keys.Length == 0) return 1f;
            if (keys.Length == 1) return keys[0];
            k = Mathf.Clamp01(k);
            float t = k * (keys.Length - 1);
            int i0 = Mathf.Min((int)t, keys.Length - 2);
            float f = t - i0;
            f = f * f * (3f - 2f * f);
            return Mathf.Lerp(keys[i0], keys[i0 + 1], f);
        }

        public static CombatFxParticle Spawn(Sprite sprite, Vector2 pos, float px, float life, FxLayer layer, int order = 0)
        {
            return sprite == null ? null : Take(sprite, pos, px, life, layer, order);
        }

        private static CombatFxParticle Take(Sprite[] frames, Vector2 pos, float px, float life, FxLayer layer, int order, bool ignoreBudget)
            => TakeCore(frames, null, pos, px, life, layer, order, ignoreBudget);

        private static CombatFxParticle Take(Sprite sprite, Vector2 pos, float px, float life, FxLayer layer, int order)
            => TakeCore(null, sprite, pos, px, life, layer, order, false);

        private static CombatFxParticle TakeCore(Sprite[] frames, Sprite sprite,
            Vector2 pos, float px, float life, FxLayer layer, int order, bool ignoreBudget)
        {
            EnsureInit();
            if (_live.Count >= EffectiveMaxLive) return null;
            if (Code.Core.AnnualTickManager.IsHighSpeed && UnityEngine.Random.value > 0.1f) return null;
            CombatFxParticle p = _free.Count > 0 ? _free.Pop() : Create();
            if (sprite != null)
            {
                p.One[0] = sprite;
                p.Frames = p.One;
                p.Fps = 0f;
            }
            else
            {
                p.Frames = frames;
                p.Fps = (frames != null && frames.Length > 1) ? 15f : 0f;
            }
            p.Loop = false;
            p.FramePhase = 0f;
            p.Pos = pos;
            p.Z = 0f;
            p.Vel = Vector2.zero;
            p.VZ = 0f;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            p.Bounces = 0;
            p.Age = 0f;
            p.Life = life;
            p.Delay = 0f;
            p.Grad = null;
            p.Size0 = p.Size1 = 1f;
            p.SizeKeys = null;
            p.Rot = 0f;
            p.Spin = 0f;
            p.FaceVel = false;
            p.Snap = false;
            p.FollowLag = 0f;
            p.FollowStep = 0f;
            p.FollowAnchor = pos;
            p.Accel = Vector2.zero;
            p.AngularAccel = 0f;
            p.Brightness = 1f;
            p.Intensity = 1f;
            p.PulseFreq = 0f;
            p.WaveAmp = 0f;
            p.LengthScale = 1f;
            p.WidthScale = 1f;
            p.Curve = 0f;
            p.Twist = 0f;
            p.BlendMode = FxBlend.Auto;
            p.AnchorBone = FxAnchor.Center;
            p.Ballistic = BallisticKind.Straight;
            p.HomingTarget = null;
            p.TurnRate = 0f;
            p.ArcHeight = 0f;
            p.CurveBend = 0f;
            p.BallisticDuration = 0f;
            p.RespondToForce = false;
            p.LockTransform = false;
            p.Held = false;
            p.Step = null;
            p.Gen++;
            if (layer == FxLayer.Cine && Code.Compat.WorldfallCompat.SkipScreenFx) layer = FxLayer.Over;
            if (!ignoreBudget && _live.Count > BrightnessBudget && UnityEngine.Random.value > 0.45f) { _free.Push(p); return null; }
            p.Cine = layer == FxLayer.Cine;
            p.ForceRealtime = false;
            p.MaxTiles = layer == FxLayer.Ground ? 12f : (layer == FxLayer.Cine ? 80f : (layer == FxLayer.Behind ? 16f : 20f));
            p.Px = px;
            p.Alive = true;
            Sprite first = sprite != null ? sprite
                : (frames != null && frames.Length > 0 ? frames[0] : null);
            p.Aspect = first != null
                ? first.rect.height / Mathf.Max(0.0001f, first.rect.width) : 1f;
            p.YRatio = p.Aspect;
            Material mat = (layer == FxLayer.Top || layer == FxLayer.Cine) ? _additive : _normal;
            if (p.BlendMode == FxBlend.Normal) mat = _normal;
            else if (p.BlendMode == FxBlend.Additive) mat = _additive;
            if (mat == null) mat = _normal;
            if (mat != null) p.R.sharedMaterial = mat;
            switch (layer)
            {
                case FxLayer.Ground:
                    p.R.sortingLayerID = _layerGround;
                    p.R.sortingOrder = 30000 + order;
                    break;
                case FxLayer.Behind:
                    p.R.sortingLayerID = _layerUnits;
                    p.R.sortingOrder = -20 + order;
                    break;
                case FxLayer.Over:
                    p.R.sortingLayerID = _layerUnits;
                    p.R.sortingOrder = 20 + order;
                    break;
                case FxLayer.Top:
                    p.R.sortingLayerID = _layerTop;
                    p.R.sortingOrder = 30010 + order;
                    break;
                default:
                    p.R.sortingLayerID = _layerTop;
                    p.R.sortingOrder = 30000 + order;
                    break;
            }
            p.R.sprite = first;
            p.R.color = Color.white;
            p.R.enabled = false;
            p.Go.SetActive(true);
            _live.Add(p);
            return p;
        }

        private static void GhostDecal(CombatFxParticle p)
        {
            try
            {
                if (p.Frames == null || p.Frames.Length == 0) return;
                if (_live.Count >= EffectiveMaxLive - 40) return;
                Sprite spr = p.Frames[0];
                if (spr == null) return;
                CombatFxParticle g = p.Frames.Length > 1
                    ? TakeCore(p.Frames, null, p.FollowAnchor, p.Px, 0.5f, FxLayer.Ground, 0, true)
                    : TakeCore(null, spr, p.FollowAnchor, p.Px, 0.5f, FxLayer.Ground, 0, true);
                if (g == null) return;
                float cur = p.SizeKeys != null
                    ? p.Size1 * SampleKeys(p.SizeKeys, p.K)
                    : Mathf.Lerp(p.Size0, p.Size1, p.K);
                g.Sized(cur, cur * 0.96f);
                Color c = p.R != null ? p.R.color : Color.white;
                g.Color(new Color(c.r, c.g, c.b, Mathf.Min(0.35f, c.a * 0.8f)), new Color(c.r, c.g, c.b, 0f));
                g.Rot = p.Rot;
                if (p.R != null) g.R.sortingOrder = p.R.sortingOrder;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatFxCore", __safeEx); }
        }

        private static CombatFxParticle Create()
        {
            GameObject go = new GameObject("genefx");
            go.transform.SetParent(_root, false);
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            return new CombatFxParticle { Go = go, Tr = go.transform, R = r };
        }


        internal static bool IsFramesLive(Sprite[] frames)
        {
            if (frames == null) return false;
            for (int i = 0; i < _live.Count; i++)
            {
                CombatFxParticle p = _live[i];
                if (p != null && p.Alive && ReferenceEquals(p.Frames, frames)) return true;
            }
            return false;
        }

        internal static bool FramesInUse(Sprite[] pFrames)
        {
            if (pFrames == null) return false;
            for (int i = 0; i < _live.Count; i++)
            {
                if (_live[i] != null && ReferenceEquals(_live[i].Frames, pFrames)) return true;
            }
            return false;
        }

        public static void Clear()
        {
            for (int i = 0; i < _live.Count; i++)
            {
                if (_live[i] != null && _live[i].Go != null) UnityEngine.Object.Destroy(_live[i].Go);
            }
            while (_free.Count > 0)
            {
                CombatFxParticle p = _free.Pop();
                if (p != null && p.Go != null) UnityEngine.Object.Destroy(p.Go);
            }
            _live.Clear();
        }
    }
}
