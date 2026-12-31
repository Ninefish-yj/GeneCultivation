using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 浸湿粘滞水丝（stick-thread，九律被动「三拍演出」水系 137 引露落点母题）：
    /// 数条粘滞水丝自胸肩垂落、贴身沿躯干拖拽，小幅左右回旋，丝身折线串珠笔触、尾端坠着将滴未滴的水珠；
    /// 丝线/水束可辨，不靠椭圆环或光斑撑场面。48×80、原点 (24,60)、0.9s、贴身 Body 锚点；无方向。
    /// </summary>
    public sealed class PxStickThread : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "stick-thread", "浸湿粘滞水丝", 48, 80, 24, 60, 0.9f, 30, "ground");

        private readonly uint[] _c;
        private readonly List<Thread> _threads;
        private float _t;

        private sealed class Thread
        {
            public float RootX, RootY, Len, Amp, Phase, Delay;
        }

        public PxStickThread() : this(23) { }

        public PxStickThread(int seed = 23)
        {
            _c = PxColor.Fit(PxWaterLib.WaterRamp(), 8);
            var r = new PxMath.Rng(seed);
            _threads = new List<Thread>();
            for (int i = 0; i < 5; i++)
            {
                _threads.Add(new Thread
                {
                    RootX = -9f + i * 4.5f + r.Range(-1.6f, 1.6f),
                    RootY = -30f + r.Range(-3f, 3f),
                    Len = r.Range(16f, 26f),
                    Amp = r.Range(1.8f, 3.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Delay = i * 0.06f
                });
            }
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        private void ThreadAt(Thread th, float f, out float x, out float y)
        {
            // 丝身随下垂长度逐渐偏向一侧，末端回旋拖拽
            float sway = th.Amp * (float)Math.Sin(_t * 3.1f + th.Phase + f * 1.6f) * f;
            x = th.RootX + sway;
            y = th.RootY + th.Len * f;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float env = PxMath.Smooth(0f, 0.08f, _t) * (1f - PxMath.Smooth(0.6f, 0.88f, _t));
            if (env <= 0.02f) return;

            foreach (var th in _threads)
            {
                float e = _t - th.Delay;
                if (e < 0f) continue;
                float k = PxMath.Smooth(0f, 0.06f, e) * env;

                const int SEG = 5;
                float px = 0f, py = 0f;
                for (int s = 1; s <= SEG; s++)
                {
                    float f = s / (float)SEG;
                    ThreadAt(th, f, out float x, out float y);
                    uint col = f < 0.35f ? _c[3] : f < 0.75f ? _c[4] : _c[5];
                    p.Line(px, py, x, y, col, 0.95f * k);
                    // 串珠亮节
                    p.Dot(x, y, f > 0.7f ? _c[6] : _c[4], 0.8f * k);
                    px = x; py = y;
                }

                // 丝尾水珠：上下轻晃，将滴未滴
                ThreadAt(th, 1f, out float tx, out float ty);
                float drip = (float)Math.Sin(_t * 4.4f + th.Phase) * 1.5f;
                PxWaterLib.Bead(p, tx, ty + drip, 0f, 6f, 2, _c, 0.9f * k);
                if (k > 0.4f) p.Dot(tx - 0.5f, ty + drip - 0.5f, PxColor.White, 0.75f * k);
            }
        }
    }
}
