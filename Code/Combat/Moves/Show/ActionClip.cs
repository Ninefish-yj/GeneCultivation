namespace Code.Combat.Moves
{
    /// <summary>
    /// 演出层的一枚残影：在时间轴 <see cref="T"/> 时刻，把单位「当下的渲染贴图」只读复制一份，
    /// 画成半透明染色剪影，留在原地（可带小幅后移/抬高）。纯数据，不引用 UnityEngine。
    /// </summary>
    public struct ActionGhost
    {
        /// <summary>发影时刻（秒，自起手计）。</summary>
        public readonly float T;
        /// <summary>相对发影瞬间身位、沿施法反方向的偏移（格）。</summary>
        public readonly float Back;
        /// <summary>抬高（格）。</summary>
        public readonly float Up;
        /// <summary>残影存留时长（秒）。</summary>
        public readonly float Life;
        /// <summary>相对本体当前渲染尺寸的缩放（越大越轻/越远）。</summary>
        public readonly float Scale;
        /// <summary>起始不透明度（之后单调淡出到 0，不做任何明暗跳变）。</summary>
        public readonly float Alpha;

        public ActionGhost(float pT, float pBack, float pUp, float pLife, float pScale, float pAlpha)
        {
            T = pT;
            Back = pBack;
            Up = pUp;
            Life = pLife;
            Scale = pScale;
            Alpha = pAlpha;
        }
    }

    /// <summary>
    /// 一条招式的「动作演出单」：在既有姿态轨（<see cref="PostureTrack"/> / PostureTracks）之上，
    /// 只补三段演出时间信息——
    ///   1) 残影时间点（<see cref="Ghosts"/>）：什么时候在身后留一份剪影；
    ///   2) 命中时刻 <see cref="HitT"/> 的一次顿帧（<see cref="HitStop"/> 秒）；
    ///   3) 命中时刻的一次局部压暗脉冲（<see cref="Dim"/> 三联参数）。
    /// 姿态本身（前倾/后仰/挤压拉伸/前探/腾空）仍完全由姿态轨决定，本单不重复描述。
    /// 纯数据，不引用 UnityEngine；时间轴与姿态轨同名轨共用 0 → Duration 同一把尺。
    /// </summary>
    public sealed class ActionClip
    {
        public readonly string Id;
        /// <summary>整段演出时长（秒），与同名姿态轨的 Duration 对齐。</summary>
        public readonly float Duration;
        /// <summary>命中时刻（秒），对准姿态轨的发力键。</summary>
        public readonly float HitT;
        /// <summary>命中瞬间的顿帧时长（秒）；&lt;= 0 表示不顿。</summary>
        public readonly float HitStop;
        /// <summary>命中瞬间是否做一次局部压暗（径向暗角脉冲，非闪烁）。</summary>
        public readonly bool Dim;
        public readonly float DimAlpha;
        public readonly float DimHold;
        public readonly float DimFade;
        /// <summary>演出主色（0xRRGGBB，与技巧自身色一致），用于残影染色。</summary>
        public readonly int TintRgb;
        /// <summary>残影时间点，按 T 升序排列。</summary>
        public readonly ActionGhost[] Ghosts;

        public ActionClip(string pId, float pDuration, float pHitT, float pHitStop,
            bool pDim, float pDimAlpha, float pDimHold, float pDimFade,
            int pTintRgb, ActionGhost[] pGhosts)
        {
            Id = pId;
            Duration = pDuration;
            HitT = pHitT;
            HitStop = pHitStop;
            Dim = pDim;
            DimAlpha = pDimAlpha;
            DimHold = pDimHold;
            DimFade = pDimFade;
            TintRgb = pTintRgb;
            Ghosts = pGhosts ?? new ActionGhost[0];
        }
    }
}