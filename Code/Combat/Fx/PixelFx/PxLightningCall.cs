namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 唤雷（上游 src/fx/moves/lightning-call.js 的移植）：一道落地闪电砸在目标点。
    /// 290×266、原点 (42,231)、时长 3s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的抬手/劈下姿势层与目标法阵按无 actor 口径省略，仅画落地闪电特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLightningCall : IPxEffect
    {
        public const int FrameW = 290;
        public const int FrameH = 266;
        public const int FrameOx = 42;
        public const int FrameOy = 231;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("lightning-call", "唤雷",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Tx = 130f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxLightningCall()
        {
            _cues = new[]
            {
                new PxCue(0f, PxMovesLib.Forever, () => new PxLightningStrike(null, null, 1),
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
