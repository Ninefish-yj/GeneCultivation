// ============================================================
// 星辰轨道·纯数学层（v1.0.5）
//
// 只做三件事：给某个阶位列出轨道参数、把「轨道相位角」换算成屏幕偏移、
// 给出该点的切线角。刻意只用 System.Math，不引用 UnityEngine，
// 因此可以脱离游戏直接单测（tests/Combat/CelestialOrbitTests.cs）。
//
// 语义约定：
//   · RadiusMul / Squash / Tilt 都以「单位身高」为基准；
//   · Tilt 是椭圆平面在屏幕上的倾角（弧度），Squash 是短轴/长轴；
//   · Speed 单位是「圈/秒」，负数表示反向公转；
//   · Phase 是亮头的初始相位（弧度），只影响亮头与行星，不影响虚线环。
// ============================================================
using System;

namespace Code.Combat.Fx
{
    /// <summary>轨道配色（决定烘焙进虚线环的三阶色，不参与运行时染色）。</summary>
    internal enum CelestialPalette
    {
        Gold,
        Ivory,
        Violet
    }

    /// <summary>一条星轨的全部静态参数。</summary>
    internal struct CelestialOrbitSpec
    {
        /// <summary>轨道半径 = 单位身高 × 本值。</summary>
        public float RadiusMul;
        /// <summary>椭圆短轴 / 长轴（俯视透视压缩）。</summary>
        public float Squash;
        /// <summary>椭圆平面在屏幕上的倾角（弧度）。</summary>
        public float Tilt;
        /// <summary>公转速度（圈/秒，负=反向）。</summary>
        public float Speed;
        /// <summary>亮头初始相位（弧度）。</summary>
        public float Phase;
        /// <summary>虚线块数量（烘焙用，越多越密）。</summary>
        public int Dashes;
        /// <summary>烘焙随机种子：同种子每次进游戏虚线一致，不会每次开档都换花纹。</summary>
        public int Seed;
        /// <summary>这条轨道上是否挂一颗带环行星。</summary>
        public bool RingedPlanet;
        public CelestialPalette Palette;
    }

    internal static class CelestialOrbits
    {
        internal const float Tau = (float)(Math.PI * 2.0);

        /// <summary>最多三条轨道（12 阶两条、13 阶三条）。</summary>
        internal const int MaxOrbits = 3;

        /// <summary>该阶位可见的轨道数；11 阶及以下不挂星辰（走原有法阵环）。</summary>
        internal static int CountForTier(int pTier)
        {
            if (pTier >= 13) return 3;
            if (pTier >= 12) return 2;
            return 0;
        }

        /// <summary>
        /// 取某阶位第 index 条轨道。半径按阶位微调：
        /// 12 阶两条轨道收得较紧（真神只是"星尘随身"），
        /// 13 阶三条轨道铺到约 2.9 倍身高（执道境的"诸星绕身"）。
        /// </summary>
        internal static CelestialOrbitSpec Spec(int pTier, int pIndex)
        {
            bool top = pTier >= 13;
            switch (pIndex)
            {
                case 1:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 2.35f : 2.05f,
                        Squash = 0.30f,
                        Tilt = 0.54f,
                        Speed = -0.30f,
                        Phase = 2.35f,
                        Dashes = 38,
                        Seed = 2207,
                        RingedPlanet = top,
                        Palette = CelestialPalette.Ivory
                    };
                case 2:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 2.85f : 2.45f,
                        Squash = 0.16f,
                        Tilt = -0.38f,
                        Speed = 0.22f,
                        Phase = 4.45f,
                        Dashes = 30,
                        Seed = 3301,
                        RingedPlanet = false,
                        Palette = CelestialPalette.Violet
                    };
                default:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 1.85f : 1.55f,
                        Squash = 0.22f,
                        Tilt = 0.04f,
                        Speed = 0.42f,
                        Phase = 0.55f,
                        Dashes = 34,
                        Seed = 1101,
                        RingedPlanet = false,
                        Palette = CelestialPalette.Gold
                    };
            }
        }

        /// <summary>
        /// 相位角 → 相对星体中心的屏幕偏移（世界格）。
        /// 先在轨道平面内取椭圆点，再按 Tilt 旋转到屏幕。
        /// </summary>
        internal static void Evaluate(CelestialOrbitSpec pSpec, float pAngle, float pUnitH,
            out float pX, out float pY)
        {
            float r = pSpec.RadiusMul * pUnitH;
            if (r < 0.01f) r = 0.01f;
            float x = (float)Math.Cos(pAngle) * r;
            float y = (float)Math.Sin(pAngle) * r * pSpec.Squash;
            float ct = (float)Math.Cos(pSpec.Tilt);
            float st = (float)Math.Sin(pSpec.Tilt);
            pX = x * ct - y * st;
            pY = x * st + y * ct;
        }

        /// <summary>
        /// 该相位处的运动切线角（度，屏幕空间，0=向右）。
        /// 虚线块与亮头都按这个角度摆放，才不会出现"斜穿椭圆"的错位感。
        /// </summary>
        internal static float TangentDegrees(CelestialOrbitSpec pSpec, float pAngle)
        {
            float dx = -(float)Math.Sin(pAngle);
            float dy = (float)Math.Cos(pAngle) * pSpec.Squash;
            return (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI) + pSpec.Tilt * (float)(180.0 / Math.PI);
        }

        /// <summary>相位点是否落在屏幕近侧（画在本体之上）。</summary>
        internal static bool IsNearSide(CelestialOrbitSpec pSpec, float pAngle)
        {
            float x, y;
            Evaluate(pSpec, pAngle, 1f, out x, out y);
            float limit = Math.Abs(pSpec.Squash) * 0.10f;
            return y > -limit;
        }
    }
}
