using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 急速（上游 status/haste）：条纹残影向后拖出，速度线在身后呼啸掠过，脚跟扬起尘土滚向后方，
    /// 前缘兜住风。100×56、原点 (64,48)、时长 1.2s 循环、地面背景。
    /// 注：上游 actor=2，残影条纹、侧边拖尾与前缘亮边都按角色 actor.mask 轮廓绘制；本工程无 actor 剪影，
    /// 本移植仅画特效层——残影轮廓与身体拖尾省略，速度线/扬尘锚点按身体固定位置放置，此为已知差异。
    /// 条纹残影、点状速度线与扬尘改编自 Sprite Fusion 的开源冲刺（https://www.spritefusion.com/pixel-art-vfx/movement），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHaste : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("haste", "急速", 100, 56, 64, 48, 1.2f, 30, "ground");

        private const float D = 1.2f;
        // 无 actor 固定体型：身体高 32、宽 24，y 自 -32 到 0
        private const float BODY_H = 32f;

        private readonly uint[] _c;
        private readonly uint _dust;
        private readonly int _seed;
        private float _t;

        public PxHaste(uint[] palette = null, string dust = "#8a8090", int seed = 4)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#4c25ab"), PxColor.Hex("#773ae4"), PxColor.Hex("#5b6cff"), PxColor.Hex("#5eb0ff"),
                PxColor.Hex("#a3dcff"), PxColor.Hex("#ccf6ff"), PxColor.Hex("#ffffff")
            }, 7);
            _dust = PxColor.Hex(dust);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 速度线：亮头、彩色身、点状尾渐细；front 为扫到身体前方的一批
        private void Lines(PxPainter p, bool front)
        {
            var C = _c;
            int count = front ? 5 : 11;
            int salt = front ? 9 : 7;
            PxStatusLib.Cycle(_t, D, count, _seed + salt, 0.12f, 0.26f, (age, life, r, i) =>
            {
                float u = age / life;
                float y = -BODY_H + r.Range(2f, BODY_H - 3f);
                float len = r.Range(10f, 26f) * (front ? 0.7f : 1f);
                float x = r.Range(-14f, 4f) - age * r.Range(160f, 240f);
                for (float d = 0; d < len; d++)
                {
                    if (d > len * 0.45f && d % 2 == 1) continue;
                    uint col = d < 2f ? C[6] : d < len * 0.4f ? C[5] : C[3];
                    float a = (1f - d / len) * (1f - u) * (front ? 0.7f : 1.1f);
                    p.Dot(x + d, y, col, a);
                }
                p.Light(x, y, C[4], 0.4f * (1f - u));
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            Lines(p, false);

            // 脚跟扬起的尘土，滚向后方
            PxStatusLib.Cycle(_t, D, 12, _seed + 5, 0.45f, 0.7f, (age, life, r, i) =>
            {
                float u = age / life;
                float foot = i % 2 != 0 ? -7f : 3f;
                float x = foot + PxStatusLib.Travel(-r.Range(50f, 100f), 0f, 3.5f, age);
                float y = -1.5f - PxStatusLib.Travel(r.Range(6f, 18f), 0f, 3.5f, age);
                float rad = r.Range(2.6f, 4.6f) * (0.6f + u);
                float k = (float)Math.Pow(1f - u, 1.2f) * Math.Min(1f, u * 10f);
                p.Disc(x, y, rad, _dust, k * 0.5f);
                p.Disc(x + rad * 0.05f, y + rad * 0.08f, rad * 0.74f, _dust, k * 0.62f);
                p.Disc(x - rad * 0.22f, y - rad * 0.3f, rad * 0.5f, C[5], k * 0.25f);
            });
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            Lines(p, true);

            // 一道冷光自身后流出，前缘闪光起伏
            p.Glow(-6f, -BODY_H * 0.5f, 22f, C[3], 0.16f);
            p.Glow(0f, -BODY_H * 0.45f, 30f, C[3], 0.16f);
            p.Glow(12f, -BODY_H * 0.5f, 10f, C[5], 0.12f + 0.06f * (float)Math.Sin((_t / D) * PxMath.TAU * 3f));
        }
    }
}
