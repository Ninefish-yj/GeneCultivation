using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 神圣天降（上游 moves/holy-smite.js 的移植）：命中点落地成一道圣光锤击——标记、落锤、白闪、石屑与裂纹。
    /// 252×182、原点 (42,151)、时长 2.8s、地面背景。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 上游含 actor 骨骼姿势层；本移植按无 actor 口径只编排特效层。
    /// </summary>
    public sealed class PxHolySmite : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "holy-smite", "神圣天降", 252, 182, 42, 151, 2.8f, 30, "ground");

        private readonly List<PxMovesShotLib.PxMoveCue> _cues = new List<PxMovesShotLib.PxMoveCue>();
        private float _t;

        public PxHolySmite()
        {
            _cues.Add(new PxMovesShotLib.PxMoveCue
            {
                T = 0f,
                X = t => 118f,
                Factory = _ => new PxSmiteCue(9)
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
