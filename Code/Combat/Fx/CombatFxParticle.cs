using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class CombatFxParticle : Code.Core.IFxHandle
    {
        internal GameObject Go;
        internal Transform Tr;
        internal SpriteRenderer R;

        internal Sprite[] Frames;
        public float Fps;
        public bool Loop;
        public float FramePhase;

        public Vector2 Pos;
        public float Z;
        public Vector2 Vel;
        public float VZ;
        public float Gravity;
        public float Drag;
        public float Bounce = -1f;
        public int Bounces;

        public float Age, Life, Delay;
        public Color[] Grad;
        public float Size0 = 1f, Size1 = 1f;
        public float[] SizeKeys;
        public float Rot, Spin;
        public float Aspect = 1f;
        public float YRatio = 1f;
        public bool FaceVel;
        public bool Snap;
        public bool Cine;
        public bool ForceRealtime;
        public Actor FollowActor;
        public Vector2 FollowOffset;
        public float FollowLag;
        public float FollowStep;
        internal Vector2 FollowAnchor;
        public float Px = 0.1f;
        public float MaxTiles = -1f;

        public Vector2 Accel = Vector2.zero;
        public float AngularAccel;
        public float Brightness = 1f;
        public float Intensity = 1f;
        public float PulseFreq;
        public float WaveAmp;
        public float LengthScale = 1f;
        public float WidthScale = 1f;
        public float Curve;
        public float Twist;
        public FxBlend BlendMode = FxBlend.Auto;
        public FxAnchor AnchorBone = FxAnchor.Center;
        public BallisticKind Ballistic = BallisticKind.Straight;
        public Actor HomingTarget;
        public float TurnRate;
        public float ArcHeight;
        /// <summary>Curve 弹道的水平曲率强度（有符号）；仅由积分器 StepCurve 读取，与 Tick 渲染层的 p.Curve 分开。</summary>
        public float CurveBend;
        public float BallisticDuration;
        public bool RespondToForce;
        public bool LockTransform;

        /// <summary>常驻标记：为 true 时不按寿命回收，直到主动 Kill；跟随单位死亡等既有清理路径仍生效。</summary>
        public bool Held;

        /// <summary>每帧推进回调（句柄 + 本帧步长）；复用池时清空，回调内可用 Gen 比对是否同一代。</summary>
        public System.Action<CombatFxParticle, float> Step;

        internal bool Alive;

        /// <summary>代际号：每次从池里取出复用自增，外部记录后比对可判断句柄是否仍是同一对象代际，防止旧引用串到复用后的新特效。</summary>
        internal int Gen;

        /// <summary>只读代际快照入口：捕获句柄时记录 <see cref="Generation"/>，后续取用前用 <see cref="IsCurrent"/> 比对。</summary>
        public int Generation => Gen;

        /// <summary>快照代际与当前代际相等才视为同一对象代际；不等说明句柄已被回收后复用给新特效，调用方须放弃对该句柄的后续写操作。
        /// 回收未复用时代际尚未变，存活判定仍走既有 Alive/Go 路径，本助手不新增存活判定、不绕过既有回收。</summary>
        public bool IsCurrent(int pGen) => pGen == Gen;

        internal readonly Sprite[] One = new Sprite[1];

        public float K => Life > 0f ? Mathf.Clamp01(Age / Life) : 1f;

        public void Kill() { Life = 0f; }

        private Color[] _g2, _g3, _g4, _g5;

        public CombatFxParticle Color(params Color[] stops) { Grad = stops; return this; }
        public CombatFxParticle Color(Color a)
        {
            Color[] g = _g3 ??= new Color[3];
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

        public CombatFxParticle SizeCurve(params float[] keys) { SizeKeys = keys; return this; }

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

        public CombatFxParticle Lagged(float pLag) { FollowLag = pLag; return this; }
        public CombatFxParticle Stepped(float pStep) { FollowStep = pStep; return this; }

        public CombatFxParticle Accelerate(Vector2 pAccel, float pAngularAccel = 0f)
        {
            Accel = pAccel; AngularAccel = pAngularAccel; return this;
        }
        public CombatFxParticle Tune(float pBrightness, float pIntensity = 1f)
        {
            Brightness = pBrightness; Intensity = pIntensity; return this;
        }
        public CombatFxParticle Pulse(float pFreq, float pAmp)
        {
            PulseFreq = pFreq; WaveAmp = pAmp; return this;
        }
        public CombatFxParticle Stretch(float pLengthScale, float pWidthScale)
        {
            LengthScale = pLengthScale; WidthScale = pWidthScale; return this;
        }
        public CombatFxParticle Bend(float pCurve, float pTwist)
        {
            Curve = pCurve; Twist = pTwist; return this;
        }
        public CombatFxParticle Blend(FxBlend pMode) { BlendMode = pMode; return this; }
        public CombatFxParticle Anchor(FxAnchor pBone) { AnchorBone = pBone; return this; }
        public CombatFxParticle SetBallistic(BallisticSpec pSpec)
        {
            if (pSpec == null) return this;
            Ballistic = pSpec.Kind;
            HomingTarget = pSpec.Target;
            TurnRate = pSpec.TurnRate;
            ArcHeight = pSpec.ArcHeight;
            CurveBend = pSpec.CurveBend;
            BallisticDuration = pSpec.Duration;
            // 职责拆分：Curve 的水平路径弯曲归积分器（读 CurveBend）；p.Curve 只服务 Tick 渲染层正弦起伏，
            // Curve 形态置零，避免积分转向与 Tick 侧向偏移在同一方向叠加。Homing/Arc 不覆盖 ApplySpecChannels 写入的 p.Curve。
            if (pSpec.Kind == BallisticKind.Curve) Curve = 0f;
            return this;
        }
        public CombatFxParticle Respond(bool pOn) { RespondToForce = pOn; return this; }
        public CombatFxParticle Locked() { LockTransform = true; return this; }
        public CombatFxParticle Hold() { Held = true; return this; }
    }
}
