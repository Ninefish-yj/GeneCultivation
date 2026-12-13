using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火箭筒发射（上游 moves/rocket-launcher.js 的移植）：先炸出一道枪口焰，火箭筒斜飞命中，炸成小爆炎。
    /// 480×244、原点 (178,198)、时长 6.56s（命中后 5.4s）、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxRocketLauncher : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "rocket-launcher", "火箭筒发射", 480, 244, 178, 198, 6.56f, 30, "ground");

        private const float Fire = 0.6f, Fly = 0.56f, Hit = 1.16f;
        private const float Mx = 34f, My = -21f, Tx = 200f;
        // 本机霰弹枪口焰内部固定高度 26，上游 cue 传 21；定位偏移补偿 5px（见报告差异说明）
        private const float MuzzleY = 26f - 21f;

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxRocketLauncher()
        {
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Fire,
                X = _ => Mx,
                Y = _ => MuzzleY,
                Factory = _ => new PxMuzzleShotgun()
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Fire,
                Until = Hit,
                X = t => Mx + 10f + (float)System.Math.Pow(t - Fire, 1.5)
                    * ((Tx - Mx - 16f) / (float)System.Math.Pow(Fly, 1.5)),
                Y = _ => My,
                Factory = _ => new PxRocket()
            });
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = Hit,
                X = _ => Tx,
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
