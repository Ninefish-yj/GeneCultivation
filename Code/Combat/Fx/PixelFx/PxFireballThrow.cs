using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 掷火球（上游 moves/fireball-throw.js 的移植）：掌心先聚一团火法球，脱手斜飞出去，命中点炸成小爆炎。
    /// 356×244、原点 (64,198)、时长 6.81s（命中后 5.4s）、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxFireballThrow : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "fireball-throw", "掷火球", 356, 244, 64, 198, 6.81f, 30, "ground");

        private const float Throw = 0.95f, Fly = 0.46f, Hit = 1.41f;

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxFireballThrow()
        {
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = 0.08f,
                Until = Throw,
                Factory = _ => new PxChargeOrb(PxMovesShotLib.FirePal(), 5)
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Throw,
                Until = Hit,
                X = t => 28f + (t - Throw) * 340f,
                Y = t => -22f,
                Factory = _ => new PxFireball()
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Hit,
                X = t => 190f,
                Factory = _ => new PxSmallExplosion()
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
