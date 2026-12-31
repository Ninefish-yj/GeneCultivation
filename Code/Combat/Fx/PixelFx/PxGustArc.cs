using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风气浪（gust-arc，九律被动「三拍演出」火系 003 焚风落点母题）：
    /// 自锚点向前（+x，被推方向）掀起一道前推的热浪月牙锋——前缘收成贴地最厚、顶部起尖的弧形浪头，
    /// 锋缘亮淡橙白、锋身橙红，后随低淡尘雾与数粒火星前抛；轮廓是弧/浪头，不做三角楔子或平直光束。
    /// 160×72、原点 (28,56)、1.0s、地面；领域圈半径 46px，浪头前缘收在判定圈内（reach 44px），不越界被裁。定向（运行时按需镜像）。
    /// </summary>
    public sealed class PxGustArc : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "gust-arc", "焚风气浪", 160, 72, 28, 56, 1.0f, 30, "ground");

        /// <summary>领域圈（边界环）在画布上的水平半径 px：46。</summary>
        public float DiskRadiusPx { get { return 46f; } }

        private static readonly uint[] Hot =
        {
            PxColor.Hex("#fff3d8"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10")
        };
        private static readonly uint[] Dust =
        {
            PxColor.Hex("#8a7a6a"), PxColor.Hex("#6a5a52"), PxColor.Hex("#4a3e3c"),
            PxColor.Hex("#332a2c")
        };

        private sealed class Spark
        {
            public float X0, Y0, VX, VY, Life, T0, Size;
        }

        private readonly List<Spark> _sparks;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxGustArc() : this(41) { }

        public PxGustArc(int seed = 41)
        {
            _r = new PxMath.Rng(seed);
            _sparks = new List<Spark>();
            for (int i = 0; i < 6; i++)
            {
                _sparks.Add(new Spark
                {
                    X0 = _r.Range(0f, 8f),
                    Y0 = -_r.Range(4f, 16f),
                    VX = _r.Range(28f, 55f),
                    VY = -_r.Range(12f, 32f),
                    Life = _r.Range(0.45f, 0.7f),
                    T0 = _r.Range(0.02f, 0.2f),
                    Size = _r.Range(0.8f, 1.4f)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        private float Env()
        {
            return PxMath.Smooth(0f, 0.07f, _t) * (1f - PxMath.Smooth(0.55f, 0.95f, _t));
        }

        private float Reach()
        {
            return 44f * PxMath.OutCubic(PxMath.Seg(_t, 0f, 0.45f));
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float env = Env();
            if (env <= 0.02f) return;
            float reach = Reach();

            // 后随低淡尘雾（几团，不连成连续板条）
            for (int i = 0; i < 4; i++)
            {
                float dx = reach * 0.2f + i * reach * 0.16f;
                float dy = -3f - 2f * PxMath.Noise(i * 1.7f, 9);
                p.Dot(dx, dy, Dust[1], 0.30f * env);
                p.Dot(dx + 1.5f, dy - 1f, Dust[0], 0.22f * env);
            }

            // 前推热浪月牙锋：贴地最厚、顶部起尖的弧形浪头
            PxImpactsLib.FrontCrescent(p, reach, 1, 18f, 5f,
                new[] { Hot[1], Hot[2], Hot[3] }, 0.85f * env);

            // 前缘一团暖光（压底光，主形仍是月牙锋，非圆盘母题）
            p.Glow(reach, -10f, 13f, Hot[2], 0.18f * env);

            // 火星沿气浪前抛、上飘后熄灭
            foreach (var sp in _sparks)
            {
                float age = _t - sp.T0;
                if (age < 0f || age > sp.Life) continue;
                float k = 1f - age / sp.Life;
                PxFireLib.Drift(sp.X0, sp.Y0, sp.VX, sp.VY, age, 0f, 12f, 1.2f, 1.4f,
                    out float x, out float y, out float vx, out float vy);
                if (y > -1f) y = -1f;
                PxFireLib.Spark(p, x, y, vx, vy, k, new[] { Hot[1], Hot[2], Hot[3], Hot[5] });
            }
        }
    }
}
