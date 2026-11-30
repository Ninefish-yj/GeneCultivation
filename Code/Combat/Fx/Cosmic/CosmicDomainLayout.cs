// ============================================================
// 领域星云·纯数学层（v1.0.6）
//
// 参考《执道境·诸星绕身》后半段「维度宇宙」：真神展开领域时，
// 脚下不再只是一圈法阵，而是一整片深空——星云盘铺到视野边缘，
// 雾带从中心甩出去，恒星悬在上方，偶尔有流星掠过。
//
// 本文件只放可以脱离 Unity 单测的数学：
//   · 星云半径 / 盘径按阶位分档；
//   · 恒星/漩涡的缓慢漂移、流星周期与轨迹、呼吸包络。
//
// 全部坐标都先按「星云半径 = 1」归一化，运行时再乘 RadiusForTier，
// 这样同一套参数在 12/13 阶上只是整体缩放，观感比例不会走样。
// ============================================================
using System;

namespace Code.Combat.Fx
{
    internal static class CosmicDomainLayout
    {
        internal const float Tau = (float)(Math.PI * 2.0);

        /// <summary>挂载门槛：12 阶真神起（与星辰绕身同门槛）。</summary>
        internal const int MinTier = 12;

        /// <summary>流星数量固定三颗（错峰划过）。</summary>
        internal const int MeteorCount = 3;

        /// <summary>流星单次飞行时长（秒）。</summary>
        internal const float MeteorDuration = 1.05f;

        /// <summary>该阶位是否展开星云。</summary>
        internal static bool AnyForTier(int pTier)
        {
            return pTier >= MinTier;
        }

        /// <summary>
        /// 星云视觉半径（格）。逻辑领域半径 12 阶 27 / 13 阶 37，
        /// 视觉取 22 / 30：略小于逻辑值，避免盘面被屏幕切出直角边。
        /// </summary>
        internal static float RadiusForTier(int pTier)
        {
            if (pTier >= 14) return 34f;
            if (pTier >= 13) return 30f;
            if (pTier >= 12) return 22f;
            return 0f;
        }

        /// <summary>深空盘直径（格）：比半径再外溢 8%，让边缘淡出留在屏幕外。</summary>
        internal static float DiskDiameter(int pTier)
        {
            return RadiusForTier(pTier) * 2.16f;
        }

        /// <summary>星云带贴图直径（格）：雾带只铺内圈，外圈交给深空盘。</summary>
        internal static float BandDiameter(int pTier)
        {
            return RadiusForTier(pTier) * 1.46f;
        }

        /// <summary>恒星漂浮：在中心偏上画一个缓慢的横向 8 字，不参与公转。</summary>
        internal static void StarOffset(float pTime, float pPhase, float pRadius, out float pX, out float pY)
        {
            pX = (float)Math.Sin(pTime * 0.13f + pPhase) * pRadius * 0.17f;
            pY = pRadius * 0.44f + (float)Math.Cos(pTime * 0.091f + pPhase) * pRadius * 0.09f;
        }

        /// <summary>星云漩涡：固定偏左下，轻微漂移，靠自转出旋臂。</summary>
        internal static void VortexOffset(float pTime, float pPhase, float pRadius, out float pX, out float pY)
        {
            pX = -pRadius * 0.40f + (float)Math.Sin(pTime * 0.052f + pPhase) * pRadius * 0.07f;
            pY = -pRadius * 0.30f + (float)Math.Cos(pTime * 0.043f + pPhase) * pRadius * 0.06f;
        }

        /// <summary>星云带自转角速度（弧度/秒，两条反向，制造层次）。</summary>
        internal static float BandSpin(int pIndex)
        {
            return pIndex == 0 ? 0.016f : -0.011f;
        }

        /// <summary>流星周期（秒）：7~13 秒一颗，三条错峰。</summary>
        internal static float MeteorPeriod(int pSeed)
        {
            return 7f + 6f * Hash01(pSeed * 31 + 7);
        }

        /// <summary>
        /// 当前时刻某颗流星是否在飞。返回归一化起点/方向（相对星云半径），
        /// pK 为生命进度 0..1；不在飞行段返回 false。
        /// </summary>
        internal static bool MeteorAt(float pTime, int pSeed, out float pK,
            out float pX0, out float pY0, out float pDx, out float pDy)
        {
            float period = MeteorPeriod(pSeed);
            float shifted = pTime + Hash01(pSeed * 17 + 3) * period;
            float cycle = (float)Math.Floor(shifted / period);
            float local = shifted - cycle * period;
            pK = local / MeteorDuration;
            if (pK >= 1f)
            {
                pX0 = pY0 = pDx = pDy = 0f;
                return false;
            }
            float a = Hash01(pSeed * 101 + (int)cycle * 13) * Tau;
            // 起点贴圆盘边缘，斜穿到对侧；y 压扁与星云盘透视一致
            pX0 = (float)Math.Cos(a) * 0.92f;
            pY0 = (float)Math.Sin(a) * 0.92f * 0.62f;
            pDx = -(float)Math.Cos(a) * 1.70f;
            pDy = -(float)Math.Sin(a) * 1.70f * 0.62f;
            return true;
        }

        /// <summary>入场撑开包络（smoothstep）。</summary>
        internal static float EnterEase(float pAge, float pEnterSeconds)
        {
            if (pAge <= 0f) return 0f;
            if (pEnterSeconds <= 0f) return 1f;
            float k = pAge / pEnterSeconds;
            if (k >= 1f) return 1f;
            return k * k * (3f - 2f * k);
        }

        /// <summary>整体呼吸（0.90~1.00），用于盘面与雾带亮度。</summary>
        internal static float Breath(float pTime, float pPhase)
        {
            return 0.90f + 0.10f * (float)Math.Sin(pTime * 1.3f + pPhase);
        }

        /// <summary>恒星脉动（0.86~1.00），幅度比盘面大一点。</summary>
        internal static float StarPulse(float pTime, float pPhase)
        {
            return 0.86f + 0.14f * (float)Math.Sin(pTime * 1.05f + pPhase);
        }

        /// <summary>确定性哈希 0..1（同一 seed 在任何设备一致）。</summary>
        internal static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
