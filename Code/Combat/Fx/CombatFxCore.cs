// ============================================================
// 战斗表现层·粒子核心（v0.18.47）
// 通用 Fx 体系：
//   - SpriteRenderer 池化粒子（无 GC 压力）
//   - 五层渲染（地面/单位后/单位前/顶层/电影幕上）
//   - 简单物理（重力/拖拽/弹跳）+ 颜色渐变 + 帧动画 + 旋转
// 独立模块，不依赖业务逻辑；业务侧通过 CombatFxDirector 调用。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>特效渲染层级：地面（划痕/圆环）/单位后（残影）/单位前（光晕）/顶层（火花/闪光）/电影幕上（暗幕中仍亮的演出）</summary>
    public enum FxLayer
    {
        Ground,
        Behind,
        Over,
        Top,
        Cine
    }

    /// <summary>逐条粒子混合模式：Auto=按图层默认；Normal/Additive 覆盖。</summary>
    public enum FxBlend
    {
        Auto,
        Normal,
        Additive
    }

    /// <summary>部位锚点近似（原版无骨骼变换暴露，仅做相对偏移）：居中/头部/手部/武器。</summary>
    public enum FxAnchor
    {
        Center,
        Head,
        Hand,
        Weapon
    }


    /// <summary>粒子池 + 渲染核心。单例静态，游戏世界生命周期由 CombatFxDirector.ClearAll 管理。</summary>
    public static partial class CombatFxCore
    {
        /// <summary>v0.28.60：单个特效粒子的世界直径上限（格）</summary>
        /// <summary>v0.28.86：单粒子世界直径上限（格）——丰富模式 8 格，普通模式 5 格</summary>
        public static float MaxWorldTiles => Code.Core.GeneCultivationConfig.EnableRichFx ? 8f : 5f;
        private const int MaxLive = 1500;

        /// <summary>v0.47.30：按性能档位收紧存活粒子上限（UltraLow 时 1500 个粒子更新要 20~29ms）</summary>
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

        /// <summary>同屏粒子上限（超过后只保留 55% 的新增）</summary>
        public static int BrightnessBudget = 220;
        private static readonly List<CombatFxParticle> _live = new List<CombatFxParticle>();
        private static readonly Stack<CombatFxParticle> _free = new Stack<CombatFxParticle>();
        private static Transform _root;
        private static Material _normal;
        /// <summary>v0.48.4：叠加混合材质（顶层/电影层），让白核真正发光而不是糊成白块。</summary>
        private static Material _additive;
        private static int _layerGround, _layerUnits, _layerTop, _layerScreen;

        public static int Live => _live.Count;

        /// <summary>活跃粒子只读视图（供 Fx 物理场遍历施力；只读，禁止回调内回收/增删）。</summary>
        internal static System.Collections.Generic.IReadOnlyList<CombatFxParticle> LiveParticles => _live;
        /// <summary>v0.47.9：池中空闲粒子数（诊断用）</summary>
        public static int FreeCount => _free.Count;

        /// <summary>
        /// 单位死亡时立即释放所有跟随该单位的粒子（光环/膜/拖尾/状态附着/循环帧书等）。
        /// 跟随件本会在下一帧更新时按 FollowActor.isAlive() 回收；这里在死亡钩子同步主动 Kill，
        /// 避免脱体/极端时序下长寿命（9999s）图元留在尸体或原地成为残留。仅标记 Life=0，真正回收走主循环。
        /// </summary>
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
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CombatFxCore] ReleaseActorFx: " + e.Message); }
        }

        /// <summary>v0.57.0：屏幕演出层复用的材质（EnsureInit 后有效）。</summary>
        internal static Material AdditiveMaterial { get { EnsureInit(); return _additive; } }
        internal static Material NormalMaterial { get { EnsureInit(); return _normal; } }

        /// <summary>v0.59.27：屏幕演出（全屏白闪/集中线）排序层 ID——贴相机的全屏覆盖，取最高世界层压过地块/单位/覆盖物。</summary>
        internal static int ScreenLayerId { get { EnsureInit(); return _layerScreen; } }

        /// <summary>部位锚点相对单位中心的偏移近似（世界格；原版无骨骼变换暴露，仅固定偏移）。</summary>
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

        /// <summary>原版 fx 特效帧宽归一化：把 EffectsLibrary 特效缩放到「目标世界宽」。
        /// 原版 fx 素材帧宽大（256px+），EffectsLibrary 的 prepare(scale) 是精灵缩放倍数
        /// （世界宽 = scale×帧宽/PPU），硬编码 0.5 倍依然有 1~2 世界单位宽（2~4 倍人类单位），
        /// 是"护盾/爆炸为什么这么大"的根因。这里按 pixelsPerUnit 归一化：localScale = 目标宽×PPU/帧宽。
        /// </summary>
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
            catch (System.Exception) { /* 原版特效缺帧时静默保持默认 */ }
        }

        // v0.47.4：Camera.main 按帧缓存。OnScreen 在每次命中里会被调用 10~30 次，
        // 而 Camera.main 是 tag 查找（每次约微秒级），全部集中到每帧一次。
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

        /// <summary>当前是否在屏幕内（世界坐标 → 屏幕，宽松边界）。</summary>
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
            // v0.28.70：先取 Objects，再取特效层；EffectsBack 不存在时降级到 Objects(-40)，避免落到默认层（在地形之下 → 看不见）
            // v0.30.1：以"世界地图渲染层"为基准——地形就在这一层，用超高 order 才能压在地形之上
            int worldLayer = -1;
            try
            {
                if (World.world != null)
                {
                    var wr = World.world.GetComponent<SpriteRenderer>();
                    if (wr != null) worldLayer = wr.sortingLayerID;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            _layerUnits = Layer("Objects");
            if (_layerUnits < 0) _layerUnits = worldLayer;
            if (_layerUnits < 0) _layerUnits = 0;
            // v0.30.0：按反编译可用的排序层（Objects / MapOverlay）取层；EffectsBack 在本工程不存在
            _layerGround = worldLayer >= 0 ? worldLayer : Layer("MapOverlay");
            if (_layerGround < 0) _layerGround = _layerUnits;
            _layerTop = worldLayer >= 0 ? worldLayer : Layer("EffectsTop");
            if (_layerTop < 0) _layerTop = _layerUnits;
            // v0.59.27：屏幕演出层（贴相机全屏白闪/集中线）——取最高世界层 MapOverlay，压过地块/单位/覆盖物；
            // 不存在再回落 EffectsTop / _layerTop，绝不回落默认层 0（在地形之下 → 完全看不见）
            _layerScreen = Layer("MapOverlay");
            if (_layerScreen < 0) _layerScreen = Layer("EffectsTop");
            if (_layerScreen < 0) _layerScreen = _layerTop;
        }

        private static int Layer(string name)
        {
            int id = SortingLayer.NameToID(name);
            if (SortingLayer.IsValid(id)) return id;
            // v0.28.81：名字不存在时从现有层里挑一个可用的，绝不回落默认层 0（会被地形盖住 → 完全看不到特效）
            try
            {
                var layers = SortingLayer.layers;
                if (layers != null && layers.Length > 0)
                {
                    string want = name.ToLowerInvariant();
                    for (int i = 0; i < layers.Length; i++)
                    {
                        string ln = layers[i].name.ToLowerInvariant();
                        if (ln.Contains("object") || ln.Contains("unit") || ln.Contains(want)) return layers[i].id;
                    }
                    Code.Core.DSDebug.Warning("[GeneCultivation] 排序层 " + name + " 不存在，回落到 " + layers[layers.Length - 1].name);
                    return layers[layers.Length - 1].id;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return -1;
        }

        // ----------------------------------------------------------- 生成 --

        /// <summary>新建特效精灵；预算耗尽返回 null（调用方直接跳过）。</summary>
        public static CombatFxParticle Spawn(Sprite[] frames, Vector2 pos, float px, float life, FxLayer layer, int order = 0, bool ignoreBudget = false)
        {
            return frames == null || frames.Length == 0 ? null : Take(frames, pos, px, life, layer, order, ignoreBudget);
        }

        /// <summary>关键帧采样（段内 smoothstep，避免逐段折线看起来"一顿一顿"）。</summary>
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

        /// <summary>v0.48.4：两个 Spawn 重载合并为唯一实现——池化、默认参数复位、层级排序、材质、宽高比。</summary>
        private static CombatFxParticle TakeCore(Sprite[] frames, Sprite sprite,
            Vector2 pos, float px, float life, FxLayer layer, int order, bool ignoreBudget)
        {
            EnsureInit();
            if (_live.Count >= EffectiveMaxLive) return null;
            // v0.45.2 高倍速适配：>50倍速下，粒子生成概率降低90%，避免疯狂生成卡死
            if (Code.Core.AnnualTickManager.IsHighSpeed && UnityEngine.Random.value > 0.1f) return null;
            CombatFxParticle p = _free.Count > 0 ? _free.Pop() : Create();
            if (sprite != null)
            {
                // 单帧图元无动画（多帧走 frames 分支自动 15fps）
                p.One[0] = sprite;
                p.Frames = p.One;
                p.Fps = 0f;
            }
            else
            {
                p.Frames = frames;
                // v0.21.6.2 帧动画修复：多帧素材自动按 15fps 播放（单帧图元保持 0 不变）。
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
            // 补全参数通道复位（默认值=现状行为）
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
            p.BallisticDuration = 0f;
            p.RespondToForce = false;
            p.LockTransform = false;
            // v0.29.0：安装了 Worldfall（3D）时，屏幕层特效会糊住 3D 画面 → 直接降级为世界层
            if (layer == FxLayer.Cine && Code.Compat.WorldfallCompat.SkipScreenFx) layer = FxLayer.Over;
            // v0.29.5：亮度预算——同屏粒子过多时按概率丢弃新增（降低光污染，不牺牲关键演出）
            // v0.47.0 修复池泄漏：拒绝时把已 Pop 的粒子还池，避免 _free 被抽干后无限 new。
            if (!ignoreBudget && _live.Count > BrightnessBudget && UnityEngine.Random.value > 0.45f) { _free.Push(p); return null; }
            p.Cine = layer == FxLayer.Cine;
            p.ForceRealtime = false;
            p.MaxTiles = layer == FxLayer.Ground ? 12f : (layer == FxLayer.Cine ? 80f : (layer == FxLayer.Behind ? 16f : 20f));
            p.Px = px;
            p.Alive = true;
            // v0.18.72：素材宽高比（取首帧像素 rect，无需 bounds 开销）
            Sprite first = sprite != null ? sprite
                : (frames != null && frames.Length > 0 ? frames[0] : null);
            p.Aspect = first != null
                ? first.rect.height / Mathf.Max(0.0001f, first.rect.width) : 1f;
            p.YRatio = p.Aspect;
            // v0.48.4：顶层/电影层用叠加混合（白核发光）；无叠加着色器时回退普通混合
            Material mat = (layer == FxLayer.Top || layer == FxLayer.Cine) ? _additive : _normal;
            // 逐条混合模式覆盖：Normal/Additive 优先于图层默认
            if (p.BlendMode == FxBlend.Normal) mat = _normal;
            else if (p.BlendMode == FxBlend.Additive) mat = _additive;
            if (mat == null) mat = _normal;
            if (mat != null) p.R.sharedMaterial = mat;
            switch (layer)
            {
                case FxLayer.Ground:
                    p.R.sortingLayerID = _layerGround;
                    // v0.29.9：降级层用 +8（地形按 Y 排的 order 通常远大于 -40，会把法阵盖住）
                    p.R.sortingOrder = 30000 + order;   // 压在世界地图之上（地形同层）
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
                default: // Cine：压过一切（含暗幕）
                    p.R.sortingLayerID = _layerTop;
                    p.R.sortingOrder = 30000 + order;
                    break;
            }
            p.R.sprite = first;
            p.R.color = Color.white;
            p.R.enabled = false; // 首次 Update 到位后再显示
            p.Go.SetActive(true);
            _live.Add(p);
            return p;
        }

        /// <summary>
        /// 死区跟随重锚时，在旧锚点留一枚短命残环（v0.59.31）。
        /// 只复制原粒子的图元/尺寸/朝向，寿命 0.5s 指数淡出——
        /// 让"光环留在走过的地方"有可见痕迹，而不是凭空瞬移。
        /// </summary>
        private static void GhostDecal(CombatFxParticle p)
        {
            try
            {
                if (p.Frames == null || p.Frames.Length == 0) return;
                if (_live.Count >= EffectiveMaxLive - 40) return;   // 池紧张时不加料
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
            catch (System.Exception) { /* 残环纯装饰，出问题静默跳过 */ }
        }

        private static CombatFxParticle Create()
        {
            GameObject go = new GameObject("genefx");
            go.transform.SetParent(_root, false);
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            return new CombatFxParticle { Go = go, Tr = go.transform, R = r };
        }


        /// <summary>v0.48.5：帧序列是否仍被存活粒子引用（供图元帧缓存安全回收纹理）。</summary>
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

        /// <summary>v0.59.8：该帧书是否仍被存活粒子引用（外部帧书卸载前的保护检查）。</summary>
        internal static bool FramesInUse(Sprite[] pFrames)
        {
            if (pFrames == null) return false;
            for (int i = 0; i < _live.Count; i++)
            {
                if (_live[i] != null && ReferenceEquals(_live[i].Frames, pFrames)) return true;
            }
            return false;
        }

        /// <summary>世界销毁/存档切换时清空全部演出。</summary>
        public static void Clear()
        {
            // v0.47.0：原来只 SetActive(false) + 清列表，粒子 GameObject 仍挂在 DontDestroyOnLoad 的 _root 下，
            // 每切一次世界就永久多留一批。这里真正 Destroy 掉（池对象一起清），下次重建从空池开始。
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
            // v0.59.34：常驻帧书去重表随世界清空（粒子已在上面的循环里销毁，不必再 Kill）
            ExternalFxPlayer.ClearLooped();
            // v0.59.8：世界切换时一并卸掉外部帧书贴图，避免换档后旧素材常驻显存
            ExternalFxLibrary.Clear();
        }
    }
}
