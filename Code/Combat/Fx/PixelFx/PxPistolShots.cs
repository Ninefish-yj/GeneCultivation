using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 三连手枪射击（上游 moves/pistol-shots.js 的移植）：三发间隔开火，枪口焰、子弹曳光、命中火花逐段衔接。
    /// 378×76、原点 (111,72)、时长 2.6s、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxPistolShots : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "pistol-shots", "三连手枪射击", 378, 76, 111, 72, 2.6f, 30, "ground");

        private static readonly float[] Shots = { 0.14f, 0.42f, 0.7f };
        private const float Fly = 0.12f, Tx = 180f, By = -32f, Mx = 28f;
        // 本机枪口焰内部固定高度 26，上游 cue 传 32；定位偏移补偿 6px（见报告差异说明）
        private const float MuzzleY = 26f - 32f;

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxPistolShots()
        {
            foreach (float t in Shots)
            {
                _cues.Add(new PxMovesShotLib.PxMoveCue
                {
                    T = t,
                    X = _ => Mx,
                    Y = _ => MuzzleY,
                    Factory = _ => new PxMuzzlePistol()
                });
                _cues.Add(new PxMovesShotLib.PxMoveCue
                {
                    T = t,
                    Until = t + Fly,
                    X = u => Mx + 4f + (u - t) * ((Tx - Mx - 14f) / Fly),
                    Y = _ => By,
                    Factory = _ => new PxBulletTracer()
                });
                _cues.Add(new PxMovesShotLib.PxMoveCue
                {
                    T = t + Fly,
                    X = _ => Tx - 10f,
                    Y = _ => 0f,
                    Factory = _ => new PxHitSpark(null, 28f, 0.1f, 4)
                });
            }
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
