using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拉弓射箭（上游 moves/arrow-shot.js 的移植）：弓位攒劲一瞬，离弦飞一支箭，命中点迸出命中火花。
    /// 300×74、原点 (38,66)、时长 1.9s、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxArrowShot : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "arrow-shot", "拉弓射箭", 300, 74, 38, 66, 1.9f, 30, "ground");

        private const float Loose = 0.56f, Hit = 0.80f;
        private const float From = 30f, To = 180f;
        private static readonly float Speed = (To - From) / (Hit - Loose);

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxArrowShot()
        {
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Loose,
                Until = Hit,
                X = t => From + (t - Loose) * Speed,
                Y = t => -28f,
                Factory = _ => new PxArrow()
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Hit,
                X = t => To - 10f,
                Y = t => 0f,
                Factory = _ => new PxHitSpark(null, 30f, 0.1f, 4)
            });
        }

        public void Update(float dt)
        {
            _t += dt;
            PxMovesShotLib.UpdateCues(_cues, _t, dt, _ => null);
        }

        public void DrawBack(PxPainter p)
        {
            PxMovesShotLib.DrawCuesBack(p, _cues, _t, Meta.Ox, Meta.Oy);
        }

        public void Draw(PxPainter p)
        {
            PxMovesShotLib.DrawCuesFront(p, _cues, _t, Meta.Ox, Meta.Oy);
        }
    }
}
