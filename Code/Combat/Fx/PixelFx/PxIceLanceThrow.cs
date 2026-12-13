using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 掷冰矛（上游 moves/ice-lance-throw.js 的移植）：掌心聚一团冰法球，脱手飞出一根冰矛，命中点雪片迸发。
    /// 310×136、原点 (86,134)、时长 4.34s（命中后 3.2s）、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxIceLanceThrow : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "ice-lance-throw", "掷冰矛", 310, 136, 86, 134, 4.34f, 30, "ground");

        private const float Throw = 0.8f, Fly = 0.34f, Hit = 1.14f;
        private const float From = 34f, To = 170f;
        private static readonly float Speed = (To - From) / Fly;

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxIceLanceThrow()
        {
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = 0.06f,
                Until = Throw,
                Factory = _ => new PxChargeOrb(PxMovesShotLib.IcePal(), 5)
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Throw,
                Until = Hit,
                X = t => From + (t - Throw) * Speed,
                Y = t => -24f,
                Factory = _ => new PxIceLanceCue(13)
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Hit,
                X = t => To,
                Y = t => -26f,
                Factory = _ => new PxSnowBurst(9, 8)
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
