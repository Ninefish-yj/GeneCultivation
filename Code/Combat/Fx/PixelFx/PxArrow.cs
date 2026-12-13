using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 箭矢（上游 projectiles/arrow）：一支飞行中的箭——钢制宽镞迎着光、木杆、被风撩动的尾羽，
    /// 箭头与羽尾各拖出气流丝，偶尔还有小涡。112×32、原点 (92,16)、时长 0.6s 循环、夜空背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxArrow : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("arrow", "箭矢", 112, 32, 92, 16, 0.6f, 30, "sky");

        // 箭镞（朝右，尖端在 (0,0)）：L 高光、s 亮面、S 钢面、d 暗面、D 暗钢、b 木色、W 白点
        private static readonly string[] Head =
        {
            "..LL....",
            "..sLLL..",
            "bbsSSSSW",
            "..dDDD..",
            "..DD...."
        };

        // 尾羽的三个姿态（扑动），A/a 羽毛亮暗、C/c 羽根、k 杆、n 杆暗部
        private static readonly string[][] Fletch =
        {
            new[]
            {
                "AAa.........",
                ".aAAa.......",
                "..aaAAa.....",
                "nkkkkkkkkkkk",
                "..cCCc......",
                ".cCCc.......",
                "CCc........."
            },
            new[]
            {
                ".AAa........",
                "..aAAa......",
                "..aaAAAa....",
                "nkkkkkkkkkkk",
                "..cCCCc.....",
                "..cCCc......",
                ".CCc........"
            },
            new[]
            {
                "AAAa........",
                "aAAa........",
                ".aaAAa......",
                "nkkkkkkkkkkk",
                "..ccCc......",
                "cCCc........",
                "CCc........."
            }
        };

        private const float Len = 36f;
        private const float Left = -92f + 2f;

        private readonly uint[] _pl;
        private readonly uint[] _wood;
        private readonly uint[] _steel;
        private readonly uint _wind;
        private readonly uint _windDim = PxColor.Hex("#2a2540");
        private readonly int _seed = 3;
        private float _t;

        public PxArrow(uint[] palette = null, uint[] wood = null, uint[] steel = null, uint wind = 0u, int seed = 3)
        {
            _pl = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#7a1f2c"), PxColor.Hex("#b8323c"), PxColor.Hex("#e8e2d6"), PxColor.White
            }, 4);
            _wood = PxColor.Fit(wood ?? new[]
            {
                PxColor.Hex("#3a2414"), PxColor.Hex("#6e4422"), PxColor.Hex("#a8723c"), PxColor.Hex("#d8a868")
            }, 4);
            _steel = PxColor.Fit(steel ?? new[]
            {
                PxColor.Hex("#2e3648"), PxColor.Hex("#5a6680"), PxColor.Hex("#9aa6ba"), PxColor.Hex("#dfe7f2")
            }, 4);
            _wind = wind != 0u ? wind : PxColor.Hex("#b8c8e8");
            _seed = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float d = Meta.Duration, ph = t / d;
            int fr = (int)Math.Floor(t * 30f + 1e-6f);

            // 箭头与羽尾撕开的气流丝：向后拉长、变细
            PxProjectileLib.Beat(t, d, 9, _seed, r => r.Range(0.14f, 0.26f), (age, life, r, idx) =>
            {
                float k = age / life;
                float top = r.Chance(0.5f) ? -1f : 1f;
                float from = r.Chance(0.6f) ? -3f : -Len + 6f;
                float x0 = from - age * r.Range(160f, 240f), len = r.Range(8f, 16f) * (0.5f + k);
                float y = 0.5f + top * (r.Range(3f, 5f) + k * r.Range(1f, 2.5f));
                if (x0 - len < Left) return;
                uint c = k < 0.4f ? _wind : PxColor.Mix(_wind, _windDim, (k - 0.4f) * 1.2f);
                p.Line(x0, y, x0 - len, y,
                    u => u < 0.25f && k < 0.4f ? PxColor.Mix(_wind, PxColor.White, 0.5f) : c,
                    u => u < 0.65f ? 1f : (1f - u) / 0.35f);
            });

            // 羽尾甩出的小涡
            PxProjectileLib.Beat(t, d, 6, _seed + 3, r => r.Range(0.15f, 0.25f), (age, life, r, idx) =>
            {
                float k = age / life, cx = -Len - 2f - age * r.Range(100f, 150f);
                float cy = 0.5f + r.Sign() * r.Range(2f, 4f);
                float a = age * 30f + r.Range(0f, PxMath.TAU), rr = 1.2f + k * 1.5f;
                if (cx < Left + 4f) return;
                for (int i = 0; i < 4; i++)
                    p.Dot(cx + (float)Math.Cos(a + i * 0.5f) * rr, cy + (float)Math.Sin(a + i * 0.5f) * rr,
                        _wind, (1f - k) * (1f - i * 0.2f));
            });

            // 杆：一条实线 + 顶端的受光短划
            p.Line(-Len + 11f, 0f, -7f, 0f, _wood[2]);
            for (float x = -Len + 14f; x < -8f; x += 6f) p.Px(x, 0f, _wood[3]);

            // 尾羽在三个姿态间扑动，比帧率还快
            int pose = (int)(PxMath.Rand(fr, _seed) * 3f);
            if (pose > 2) pose = 2;
            PxArt.Sprite(p, Fletch[pose], ch =>
            {
                switch (ch)
                {
                    case 'a': return _pl[2];
                    case 'A': return _pl[3];
                    case 'c': return _pl[0];
                    case 'C': return _pl[1];
                    case 'k': return _wood[1];
                    case 'n': return _wood[0];
                    default: return 0u;
                }
            }, -Len, -3f);

            // 箭镞：上棱受光、下棱背光、尖端一点白
            PxArt.Sprite(p, Head, ch =>
            {
                switch (ch)
                {
                    case 'L': return _steel[3];
                    case 's': return _steel[2];
                    case 'S': return _steel[2];
                    case 'd': return _steel[0];
                    case 'D': return _steel[1];
                    case 'b': return _wood[0];
                    case 'W': return PxColor.White;
                    default: return 0u;
                }
            }, -7f, -2f);

            // 刃上偶尔跑过一点反光
            float g = (ph * 2f) % 1f;
            if (g < 0.25f)
                PxSim.Sparkle(p, -5f + g * 16f, -1f, 1f + (float)Math.Round(2f * Math.Sin(g / 0.25f * Math.PI)),
                    PxColor.White, _steel[3], 0.25f);
        }
    }
}
