// ============================================================
// 战斗表现层·粒子数据（v1.0.3 从 CombatFxCore.cs 拆出）
//
// 一个粒子的全部状态与链式配置 API。与池化/渲染核心分文件：
// 业务侧约 90% 的调用是「Spawn 之后链式调整」，改动频率远高于核心循环，
// 单独成文件后两边各自增长也不会撞 800 行门禁。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 一个可复用粒子：世界坐标 + 高度（Z，画成 +y 偏移）+ 简单物理。
    /// 位置为世界单位；Px 为「每像素世界单位」。
    /// </summary>
    public sealed class CombatFxParticle : Code.Core.IFxHandle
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
}
