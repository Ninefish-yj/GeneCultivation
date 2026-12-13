namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 陨石召来（上游 src/fx/moves/meteor-call.js 的移植）：先在身前画一道施法法阵，落锤时刻一颗燃烧陨石砸向目标点。
    /// 380×240、原点 (92,212)、时长 HIT-0.62+5=6.43s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的吟唱/抬手指向姿势层按无 actor 口径省略，仅画法阵与陨石特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMeteorCall : IPxEffect
    {
        public const int FrameW = 380;
        public const int FrameH = 240;
        public const int FrameOx = 92;
        public const int FrameOy = 212;
        public const float Duration = 6.43f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("meteor-call", "陨石召来",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Hit = 2.05f;
        private const float Tx = 170f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxMeteorCall()
        {
            _cues = new[]
            {
                // 法阵：吟唱一开始就展开。
                new PxCue(0f, PxMovesLib.Forever, () => new PxMagicCircleCast(null, 1),
                    t => 0f, t => 0f),
                // 陨石：命中前 0.62s 入场，落在目标点。
                new PxCue(Hit - 0.62f, PxMovesLib.Forever, () => new PxMeteor(null, 0u, null, 2),
                    t => Tx, t => 0f),
            };
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < _cues.Length; i++) PxMovesLib.Update(_cues[i], _t, dt);
        }

        public void DrawBack(PxPainter p)
        {
            for (int i = 0; i < _cues.Length; i++) PxMovesLib.DrawBack(p, _cues[i], _t);
        }

        public void Draw(PxPainter p)
        {
            for (int i = 0; i < _cues.Length; i++) PxMovesLib.Draw(p, _cues[i], _t);
        }
    }
}
