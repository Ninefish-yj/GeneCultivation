namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重踏砸地（上游 src/fx/moves/ground-pound.js 的移植）：落地一刻在脚边炸开地面砸击（裂纹、冲击波、碎石尘）。
    /// 304×204、原点 (152,168)、时长 LAND+3.2=3.82s、30fps、地面底、one-shot。
    /// 差异：上游 actor:2 的蓄力/腾空/下坠骨骼层按无 actor 口径省略，仅画地面砸击特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGroundPound : IPxEffect
    {
        public const int FrameW = 304;
        public const int FrameH = 204;
        public const int FrameOx = 152;
        public const int FrameOy = 168;
        public const float Duration = 3.82f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ground-pound", "重踏砸地",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Land = 0.62f;

        private readonly PxCue[] _cues;
        private float _t;

        public PxGroundPound()
        {
            _cues = new[]
            {
                new PxCue(Land, PxMovesLib.Forever, () => new PxGroundSlam(null, 0u, 104f, 1),
                    t => 0f, t => 0f),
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
