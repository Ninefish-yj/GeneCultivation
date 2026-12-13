namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 踏地震刺（上游 src/fx/moves/earth-stomp.js 的移植）：跺脚一刻，目标点轰起一道石刺。
    /// 290×142、原点 (50,128)、时长 STOMP+3.4=3.46s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的提膝/跺地姿势层按无 actor 口径省略，仅画石刺破土特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEarthStomp : IPxEffect
    {
        public const int FrameW = 290;
        public const int FrameH = 142;
        public const int FrameOx = 50;
        public const int FrameOy = 128;
        public const float Duration = 3.46f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("earth-stomp", "踏地震刺",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Stomp = 0.06f;
        private const float Tx = 112f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxEarthStomp()
        {
            _cues = new[]
            {
                new PxCue(Stomp, PxMovesLib.Forever, () => new PxEarthSpike(null, 62f, 1),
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
