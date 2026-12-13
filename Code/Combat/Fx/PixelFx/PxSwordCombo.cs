namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 剑三连击（上游 src/fx/moves/sword-combo.js 的移植）：一记横斩、一记交叉双斩、一记双手重劈，
    /// 三个刀光随步法依次前移 10px。264×150、原点 (72,130)、时长 FINISH+1.6=2.975s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的三段姿势/命中判定骨骼层按无 actor 口径省略，仅画刀光特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSwordCombo : IPxEffect
    {
        public const int FrameW = 264;
        public const int FrameH = 150;
        public const int FrameOx = 72;
        public const int FrameOy = 130;
        public const float Duration = 2.975f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("sword-combo", "剑三连击",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float A = 0f;
        private const float B = 0.5f;
        private const float C = 1.04f;
        private const float Step = 10f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxSwordCombo()
        {
            _cues = new[]
            {
                // 第一斩：原地。
                new PxCue(A, PxMovesLib.Forever, () => new PxSwordSlash(null, 1),
                    t => 0f, t => 0f),
                // 第二斩：交叉双斩，前移 Step。
                new PxCue(B, PxMovesLib.Forever, () => new PxDoubleSlash(null, 2),
                    t => Step, t => 0f),
                // 第三斩：双手重劈，前移 Step×2。
                new PxCue(C, PxMovesLib.Forever, () => new PxHeavyCleave(null, 0u, 3),
                    t => Step * 2f, t => 0f),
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
