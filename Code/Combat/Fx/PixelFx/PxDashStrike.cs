namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 突进斩（上游 src/fx/moves/dash-strike.js 的移植）：一个剑斩在身前挥出，命中点一记暴击火花。
    /// 372×156、原点 (66,136)、时长 2.3s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的蹲伏/突进/收势骨骼层按无 actor 口径省略，仅画剑斩与暴击特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDashStrike : IPxEffect
    {
        public const int FrameW = 372;
        public const int FrameH = 156;
        public const int FrameOx = 66;
        public const int FrameOy = 136;
        public const float Duration = 2.3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("dash-strike", "突进斩",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Cut = 0.16f;
        private const float Hit = 0.22f;
        private const float At = 116f;
        private const float Tx = 176f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxDashStrike()
        {
            _cues = new[]
            {
                // 剑斩：出剑时刻起，落在突进位 AT。
                new PxCue(Cut, PxMovesLib.Forever, () => new PxSwordSlash(null, 1),
                    t => At, t => 0f),
                // 暴击命中火花：命中时刻起，落在目标点左侧 10px，火花抬高 28。
                new PxCue(Hit, PxMovesLib.Forever, () => new PxCritHit(null, 28f, 0.12f, 2),
                    t => Tx - 10f, t => 0f),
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
