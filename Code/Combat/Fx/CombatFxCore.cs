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

    /// <summary>
    /// 一个可复用粒子：世界坐标 + 高度（Z，画成 +y 偏移）+ 简单物理。
    /// 位置为世界单位；Px 为「每像素世界单位」。
    /// </summary>
    public sealed class CombatFxParticle
    {
        internal GameObject Go;
        internal Transform Tr;
        internal SpriteRenderer R;

        /// <summary>帧动画（多帧）；单帧时用 One。</summary>
        internal Sprite[] Frames;
        /// <summary>每秒帧数；0 = 整段生命均匀摊帧。</summary>
        public float Fps;
        public bool Loop;
        /// <summary>循环帧起始相位 0..1：并发同类帧书错开翻页起点，
        /// 避免满屏火焰/旋风按同一帧率同步扇动（锁步感）。</summary>
        public float FramePhase;

        public Vector2 Pos;
        public float Z;
        public Vector2 Vel;
        public float VZ;
        public float Gravity;
        /// <summary>每秒速度衰减（指数）。</summary>
        public float Drag;
        /// <summary>落地弹性；负数 = 不落地（原地保持）。</summary>
        public float Bounce = -1f;
        public int Bounces;

        public float Age, Life, Delay;
        /// <summary>生命期颜色渐变（均匀分布，含 alpha）。</summary>
        public Color[] Grad;
        public float Size0 = 1f, Size1 = 1f;
        /// <summary>
        /// 尺寸关键帧（v0.59.20）：非空时覆盖 Size0→Size1 的线性插值，按生命进度采样，
        /// 值 = Size1 的倍率。用来做"起手小→过冲→回落到常态"的打击弹性。
        /// </summary>
        public float[] SizeKeys;
        public float Rot, Spin;
        /// <summary>素材宽高比（高/宽，来自 sprite.rect，v0.18.72 竖素材防竖拉）。</summary>
        public float Aspect = 1f;
        /// <summary>目标高宽比（Y/X 世界尺寸比），默认=素材原始比；护盾等需压扁时单独调。</summary>
        public float YRatio = 1f;
        /// <summary>sprite 的 +y 轴朝向运动方向。</summary>
        public bool FaceVel;
        /// <summary>对齐到 texel 网格（像素锐利的贴地美术）。</summary>
        public bool Snap;
        /// <summary>电影冻结世界时仍继续运动（暗幕上演出）。</summary>
        public bool Cine;
        /// <summary>v0.59.8：击停/冻结时仍按真实时间推进（外部序列帧演出用；暂停世界时照常停）。</summary>
        public bool ForceRealtime;
        /// <summary>绑定单位（非空时每帧跟随单位位置，护盾/光环/神形类环绕演出用）。</summary>
        public Actor FollowActor;
        public Vector2 FollowOffset;
        /// <summary>
        /// 跟随迟滞（秒，v0.59.31）：0 = 每帧严格贴合；&gt;0 = 指数追随，
        /// 值越大越"被单位甩在后面再追上来"。环绕光点/头顶星芒用——
        /// 严格跟随会让三颗星看起来像钉在身上的贴图，迟滞一下才有绕体飞行的拖影。
        /// </summary>
        public float FollowLag;
        /// <summary>
        /// 跟随死区（世界格，v0.59.31）：走出该距离才重新贴到脚下，期间钉在原地。
        /// 脚下光环用——单位迈步时光环留在地面上、跨步后才换位置，
        /// 而不是像被胶水粘在脚底（配合 GhostDecal 留一枚渐隐残环）。
        /// </summary>
        public float FollowStep;
        /// <summary>死区跟随的当前锚点（世界坐标）。</summary>
        internal Vector2 FollowAnchor;
        public float Px = 0.1f;
        /// <summary>v0.28.95：该粒子允许的最大世界直径（格）；-1 按图层默认（地表12/单位层16/顶层20/电影层80）</summary>
        public float MaxTiles = -1f;

        // ---- 补全参数通道（方案《特效系统缺口补全方案》第 5 节；默认值=现状行为） ----
        /// <summary>平面加速度（格/秒²）。</summary>
        public Vector2 Accel = Vector2.zero;
        /// <summary>角加速度（度/秒²）。</summary>
        public float AngularAccel;
        /// <summary>亮度乘子，作用于最终颜色 RGB，不改 alpha；1 = 不变。</summary>
        public float Brightness = 1f;
        /// <summary>强度统一乘子（亮度/尺寸末端）；1 = 不变。</summary>
        public float Intensity = 1f;
        /// <summary>波动频率 Hz；0 = 不波动。</summary>
        public float PulseFreq;
        /// <summary>波动幅值 0..1，对尺寸/透明度做正弦调制。</summary>
        public float WaveAmp;
        /// <summary>长轴缩放（覆盖 Y 方向）；1 = 不变。</summary>
        public float LengthScale = 1f;
        /// <summary>短轴缩放（覆盖 X 方向）；1 = 不变。</summary>
        public float WidthScale = 1f;
        /// <summary>曲率：横向偏移量（格），按生命相位正弦。</summary>
        public float Curve;
        /// <summary>扭曲：旋转扰动幅值（度），叠加到 Rot。</summary>
        public float Twist;
        /// <summary>逐条混合模式覆盖；Auto 按图层默认。</summary>
        public FxBlend BlendMode = FxBlend.Auto;
        /// <summary>部位锚点近似；Center 为现状整体跟随。</summary>
        public FxAnchor AnchorBone = FxAnchor.Center;
        /// <summary>弹道模型；Straight 为现状直线匀速。</summary>
        public BallisticKind Ballistic = BallisticKind.Straight;
        /// <summary>Homing 追踪目标；null 退化为直线。</summary>
        public Actor HomingTarget;
        /// <summary>Homing 转向率（弧度/秒）。</summary>
        public float TurnRate;
        /// <summary>Arc 抛物线顶点抬高（格，作用于 Z）。</summary>
        public float ArcHeight;
        /// <summary>弹道时长（秒），用于抛物线/曲线相位归一化。</summary>
        public float BallisticDuration;
        /// <summary>是否响应 Fx 物理场（力场只作用于带此标记的 Fx 粒子，不影响原版单位）。</summary>
        public bool RespondToForce;
        /// <summary>锁定位姿/尺寸/旋转：Core 不再自动覆盖 localScale/localRotation，由外部一次性设定（拖尾线段等）。颜色淡出仍走 envelope。</summary>
        public bool LockTransform;

        internal bool Alive;

        internal readonly Sprite[] One = new Sprite[1];

        /// <summary>生命进度 0..1。</summary>
        public float K => Life > 0f ? Mathf.Clamp01(Age / Life) : 1f;

        public void Kill() { Life = 0f; }

        // v0.57.0：单色也走三停靠点，_g1 不再需要（保留注释说明去向，避免有人以为漏了）
        private Color[] _g2, _g3, _g4, _g5;

        public CombatFxParticle Color(params Color[] stops) { Grad = stops; return this; }
        public CombatFxParticle Color(Color a)
        {
            // v0.57.0：单色不再"整段一个颜色"。自动展开三停靠点：
            //   白热核心 → 本色 → 余烬（只看 RGB，保留 alpha 不变）
            // 这是同一份图元从"贴纸"变成"有燃烧过程"最便宜的一步：
            // 原来整段寿命恒色，粒子看起来像一块染色塑料。
            Color[] g = _g3 ??= new Color[3];
            // v0.59.44：核心提白系数由 0.30 收到 0.18——原口径爆发帧朝白混 30%，
            // 饱和本色被冲成浅粉/浅亮，整体发淡；保留少量白核高光即可，本色站不受影响。
            g[0] = new Color(
                Mathf.Lerp(a.r, 1f, 0.18f),
                Mathf.Lerp(a.g, 1f, 0.18f),
                Mathf.Lerp(a.b, 1f, 0.18f), a.a);
            g[1] = a;
            g[2] = new Color(a.r * 0.55f, a.g * 0.50f, a.b * 0.46f, a.a);
            Grad = g;
            return this;
        }
        public CombatFxParticle Color(Color a, Color b)
        {
            Color[] g = _g2 ??= new Color[2];
            g[0] = a; g[1] = b;
            Grad = g;
            return this;
        }
        public CombatFxParticle Color(Color a, Color b, Color c)
        {
            Color[] g = _g3 ??= new Color[3];
            g[0] = a; g[1] = b; g[2] = c;
            Grad = g;
            return this;
        }
        public CombatFxParticle Color(Color a, Color b, Color c, Color d)
        {
            Color[] g = _g4 ??= new Color[4];
            g[0] = a; g[1] = b; g[2] = c; g[3] = d;
            Grad = g;
            return this;
        }
        public CombatFxParticle Color(Color a, Color b, Color c, Color d, Color e)
        {
            Color[] g = _g5 ??= new Color[5];
            g[0] = a; g[1] = b; g[2] = c; g[3] = d; g[4] = e;
            Grad = g;
            return this;
        }

        public CombatFxParticle Sized(float from, float to) { Size0 = from; Size1 = to; return this; }

        /// <summary>尺寸关键帧：值按 Size1 的倍率，覆盖线性插值。</summary>
        public CombatFxParticle SizeCurve(params float[] keys) { SizeKeys = keys; return this; }

        /// <summary>
        /// 打击弹性预设：先小（蓄）→ 过冲 1.16 倍（命中那一下）→ 回落。
        /// 单个圆形图元加这一条曲线，就从"匀速放大"变成"有力的一下"。
        /// </summary>
        public CombatFxParticle Punch()
        {
            SizeKeys = _punchKeys ??= new[] { 0.42f, 1.18f, 1.04f, 0.86f };
            return this;
        }
        private static float[] _punchKeys;

        public CombatFxParticle Moving(Vector2 vel, float vz = 0f, float drag = 0f, float gravity = 0f)
        {
            Vel = vel;
            VZ = vz;
            Drag = drag;
            Gravity = gravity;
            return this;
        }

        /// <summary>迟滞跟随：环绕光点被单位甩开再追上来（v0.59.31）。</summary>
        public CombatFxParticle Lagged(float pLag) { FollowLag = pLag; return this; }
        /// <summary>死区跟随：脚下光环走出一格才重锚，期间留在地面（v0.59.31）。</summary>
        public CombatFxParticle Stepped(float pStep) { FollowStep = pStep; return this; }

        /// <summary>加速度：平面加速 + 角加速度。</summary>
        public CombatFxParticle Accelerate(Vector2 pAccel, float pAngularAccel = 0f)
        {
            Accel = pAccel; AngularAccel = pAngularAccel; return this;
        }
        /// <summary>外观强度：亮度乘子 + 强度乘子（1 = 不变）。</summary>
        public CombatFxParticle Tune(float pBrightness, float pIntensity = 1f)
        {
            Brightness = pBrightness; Intensity = pIntensity; return this;
        }
        /// <summary>波动：频率 Hz + 幅值 0..1；freq=0 关闭。</summary>
        public CombatFxParticle Pulse(float pFreq, float pAmp)
        {
            PulseFreq = pFreq; WaveAmp = pAmp; return this;
        }
        /// <summary>形态拉伸：长轴/短轴独立缩放（1 = 不变）。</summary>
        public CombatFxParticle Stretch(float pLengthScale, float pWidthScale)
        {
            LengthScale = pLengthScale; WidthScale = pWidthScale; return this;
        }
        /// <summary>形态曲率与扭曲：横向曲率偏移 + 旋转扰动幅值（度）。</summary>
        public CombatFxParticle Bend(float pCurve, float pTwist)
        {
            Curve = pCurve; Twist = pTwist; return this;
        }
        /// <summary>逐条混合模式覆盖。</summary>
        public CombatFxParticle Blend(FxBlend pMode) { BlendMode = pMode; return this; }
        /// <summary>部位锚点近似。</summary>
        public CombatFxParticle Anchor(FxAnchor pBone) { AnchorBone = pBone; return this; }
        /// <summary>绑定弹道模型；null 保持现状直线。</summary>
        public CombatFxParticle SetBallistic(BallisticSpec pSpec)
        {
            if (pSpec == null) return this;
            Ballistic = pSpec.Kind;
            HomingTarget = pSpec.Target;
            TurnRate = pSpec.TurnRate;
            ArcHeight = pSpec.ArcHeight;
            Curve = pSpec.CurveBend;
            BallisticDuration = pSpec.Duration;
            return this;
        }
        /// <summary>标记是否响应 Fx 物理场。</summary>
        public CombatFxParticle Respond(bool pOn) { RespondToForce = pOn; return this; }
        /// <summary>锁定位姿/尺寸/旋转，交由外部一次性设定。</summary>
        public CombatFxParticle Locked() { LockTransform = true; return this; }
    }

    /// <summary>粒子池 + 渲染核心。单例静态，游戏世界生命周期由 CombatFxDirector.ClearAll 管理。</summary>
    public static class CombatFxCore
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

        // ------------------------------------------------------------- 更新 --

        /// <summary>
        /// 每帧驱动：dt 为模拟时间步（击停/冻结时为 0），cineDt 为电影实时步（冻结时继续）。
        /// </summary>
        public static void Update(float dt, float cineDt)
        {
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                CombatFxParticle p = _live[i];
                float step = (p.Cine || p.ForceRealtime) ? cineDt : dt;
                if (p.Delay > 0f)
                {
                    p.Delay -= step;
                    if (p.Delay > 0f)
                    {
                        // v0.59.21：延迟期间必须隐藏。
                        // 旧实现只在计时上跳过（continue），SpriteRenderer 仍是 SetActive(true)，
                        // 于是"错峰"的粒子其实同帧全画出来了——环层错峰/火星错峰/扫掠全部形同虚设。
                        if (p.Go != null && p.Go.activeSelf) p.Go.SetActive(false);
                        continue;
                    }
                    if (p.Go != null && !p.Go.activeSelf) p.Go.SetActive(true);
                }
                p.Age += step;
                if (p.Life <= 0f || p.Age >= p.Life)
                {
                    Recycle(p, i);
                    continue;
                }
                // 物理积分
                if (step > 0f)
                {
                    p.Vel += p.Accel * step;
                    p.Pos += p.Vel * step;
                    p.Z += p.VZ * step;
                    p.VZ -= p.Gravity * step;
                    if (p.Drag > 0f)
                    {
                        float d = Mathf.Exp(-p.Drag * step);
                        p.Vel *= d;
                        p.VZ *= d;
                    }
                    if (p.Bounce >= 0f && p.Z <= 0f)
                    {
                        p.Z = 0f;
                        p.VZ = -p.VZ * p.Bounce;
                        if (p.Bounces > 0)
                        {
                            p.Bounces--;
                            if (p.Bounces == 0) p.VZ = 0f;
                        }
                    }
                }
                float k = p.K;
                // 弹道模型：Homing 转向追踪 / Arc 抛物线高度（Curve 法线偏移由定位段 Curve 通道承担）
                BallisticIntegrator.Step(p, step, k);
                // 绑定单位跟随（护盾/光环/神形环绕：位置每帧贴合单位，单位死亡即结束）
                // v0.59.31：三种跟随模式——严格贴合（默认）/ 迟滞（FollowLag）/ 死区留地（FollowStep）
                if (p.FollowActor != null)
                {
                    if (!p.FollowActor.isAlive())
                    {
                        Recycle(p, i);
                        continue;
                    }
                    // 与单位本体渲染位置同源（含招式位移/真实飞行高度），
                    // 避免突进/腾空时护盾、光环、附着特效被甩在原地。
                    Vector2 want = FxAnchors.Of(p.FollowActor, p.FollowActor.current_position) + p.FollowOffset;
                    want += AnchorOffset(p.AnchorBone);
                    if (p.FollowLag > 0f)
                    {
                        // 迟滞：帧率无关的指数逼近。起步被甩开、随后追平，读起来是绕体飞行而非贴图。
                        float f = step > 0f ? 1f - Mathf.Exp(-step / p.FollowLag) : 0f;
                        p.Pos = Vector2.Lerp(p.Pos, want, Mathf.Clamp01(f));
                        p.FollowAnchor = p.Pos;
                    }
                    else if (p.FollowStep > 0f)
                    {
                        // 死区：走出一格才重锚；旧位置留一枚渐隐残环，读起来是"踩过去"而不是"贴上去"。
                        if ((want - p.FollowAnchor).sqrMagnitude > p.FollowStep * p.FollowStep)
                        {
                            GhostDecal(p);
                            p.FollowAnchor = want;
                        }
                        p.Pos = p.FollowAnchor;
                    }
                    else p.Pos = want;
                }
                // 曲线弯曲：沿垂直于当前推进方向的法线正弦摆动；速度丢失（跟随/静止图元）回退固定 x 偏移。
                Vector2 bendOffset = Vector2.zero;
                if (p.Curve != 0f)
                {
                    float bend = p.Curve * Mathf.Sin(Mathf.PI * k);
                    Vector2 dir = p.Vel;
                    if (dir.sqrMagnitude > 1e-6f)
                    {
                        dir.Normalize();
                        bendOffset = new Vector2(-dir.y, dir.x) * bend;
                    }
                    else
                    {
                        bendOffset = new Vector2(bend, 0f);
                    }
                }
                Vector3 pos = new Vector3(p.Pos.x + bendOffset.x, p.Pos.y + bendOffset.y + p.Z, 0f);
                if (p.Snap)
                {
                    pos.x = Mathf.Round(pos.x / p.Px) * p.Px;
                    pos.y = Mathf.Round(pos.y / p.Px) * p.Px;
                }
                p.Tr.position = pos;
                // 帧动画
                if (p.Frames != null && p.Frames.Length > 0)
                {
                    Sprite spr;
                    if (p.Frames.Length > 1)
                    {
                        if (p.Fps > 0f)
                        {
                            // FramePhase：循环帧书按相位错开起点；非循环帧书相位为 0，必须从第 0 帧起播。
                            int f = (int)(p.Age * p.Fps + p.FramePhase * p.Frames.Length);
                            spr = p.Loop ? p.Frames[f % p.Frames.Length] : p.Frames[Mathf.Min(f, p.Frames.Length - 1)];
                        }
                        else
                        {
                            int f = Mathf.Min((int)(k * p.Frames.Length), p.Frames.Length - 1);
                            spr = p.Frames[f];
                        }
                    }
                    else spr = p.Frames[0];
                    p.R.sprite = spr;
                }
                // 颜色渐变
                if (p.Grad != null && p.Grad.Length > 0)
                {
                    if (p.Grad.Length == 1) p.R.color = p.Grad[0];
                    else
                    {
                        float t = k * (p.Grad.Length - 1);
                        int i0 = Mathf.Min((int)t, p.Grad.Length - 2);
                        int i1 = i0 + 1;
                        p.R.color = Color.Lerp(p.Grad[i0], p.Grad[i1], t - i0);
                    }
                }
                // 亮度/强度乘子 + 波动透明度调制（默认 Brightness=Intensity=1、WaveAmp=0 → 不变）
                {
                    Color col = p.R.color;
                    float shade = Mathf.Clamp(p.Brightness * p.Intensity, 0f, 2f);
                    float wave = p.PulseFreq > 0f ? Mathf.Sin(2f * Mathf.PI * p.PulseFreq * p.Age) : 0f;
                    float alphaMod = p.WaveAmp > 0f ? 1f - p.WaveAmp * 0.25f * (1f - wave) : 1f;
                    p.R.color = new Color(col.r * shade, col.g * shade, col.b * shade,
                        col.a * Mathf.Clamp01(alphaMod));
                }
                // 尺寸（Px 语义=每像素世界单位；精灵 PPU 已按 DesignPpu 补偿 → 缩放 = px*100）
                // v0.18.72：Y 按目标高宽比缩放——默认 YRatio=Aspect（=素材原始比，行为不变）；
                // 护盾等竖素材可单独压扁（96x128 护盾原高=1.33×宽会显大，YRatio=0.75 → 高≈0.32）
                if (!p.LockTransform)
                {
                float size = p.SizeKeys != null && p.SizeKeys.Length > 0
                    ? SampleKeys(p.SizeKeys, k) * Mathf.Max(0.0001f, p.Size1)
                    : Mathf.Lerp(p.Size0, p.Size1, k);
                if (p.WaveAmp > 0f)
                {
                    float waveSize = Mathf.Sin(2f * Mathf.PI * (p.PulseFreq > 0f ? p.PulseFreq * p.Age : k));
                    size *= 1f + p.WaveAmp * 0.15f * waveSize;
                }
                float sx = p.Px * 100f * size;
                // v0.28.60：单个粒子世界直径上限（默认 5 格）——防止任何图元因 px 误设被放大成整屏贴图
                float texW = 100f, ppu = 100f;
                if (p.Frames != null && p.Frames.Length > 0 && p.Frames[0] != null)
                {
                    texW = Mathf.Max(1f, p.Frames[0].rect.width);
                    ppu = Mathf.Max(1f, p.Frames[0].pixelsPerUnit);
                }
                float cap = p.MaxTiles > 0f ? p.MaxTiles : MaxWorldTiles;
                // v0.48.5：世界上限换算不能假设 PPU=100（高分辨率图元已按 DesignPpu 提升 PPU，
                // 旧公式会把上限压到 1/3，导致大号演出被悄悄缩小）
                float maxSx = (cap * ppu) / texW;
                if (sx > maxSx) sx = maxSx;
                sx *= p.WidthScale;
                float sy = sx * (p.YRatio / Mathf.Max(0.0001f, p.Aspect)) * p.LengthScale;
                p.Tr.localScale = new Vector3(sx, sy, 1f);
                if (p.FaceVel && p.Vel.sqrMagnitude > 0.0001f)
                {
                    p.Rot = Mathf.Atan2(p.Vel.y, p.Vel.x) * Mathf.Rad2Deg - 90f;
                }
                // 角速度起收缓动：有限寿命件首尾减速到 0、中段满速，消除匀速机械转；
                // 常驻循环件（Life=∞）保持恒定转速，不套用起收窗。
                p.Spin += p.AngularAccel * step;
                float spin = p.Spin;
                if (p.Life < float.PositiveInfinity && p.Spin != 0f)
                {
                    spin *= k * (1f - k) * 4f;
                }
                p.Rot += spin * step;
                float twist = p.Twist > 0f ? p.Twist * Mathf.Sin(2f * Mathf.PI * 2f * k) : 0f;
                p.Tr.localRotation = Quaternion.Euler(0f, 0f, p.Rot + twist);
                }
                p.R.enabled = true;
            }
        }

        private static void Recycle(CombatFxParticle p, int index)
        {
            // v0.47.0：swap-remove（O(1)）——原来 RemoveAt(index) 在大量粒子同时到期时是 O(n²) 搬移
            int last = _live.Count - 1;
            if (index != last) _live[index] = _live[last];
            _live.RemoveAt(last);
            p.Go.SetActive(false);
            p.Alive = false;
            p.Frames = null;
            p.Grad = null;
            p.FollowActor = null;
            _free.Push(p);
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
