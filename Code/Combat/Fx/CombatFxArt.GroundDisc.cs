using UnityEngine;

namespace Code.Combat.Fx
{
    // #427 透视地面盘片（椭圆透视圆盘）烘焙原语。
    // 纯 2D 像素烘焙：几何为横向压扁的椭圆距离场，“透视感”只由椭圆压扁比 + 烘焙明暗表达；
    // 不引入任何真 3D 场景 API（无 Mesh / MeshFilter / MeshRenderer / 3D 相机 / 世界坐标 3D 变换）。
    // 单一职责分层：EllipseCoverage 负责距离场几何，DiscShadePixel 负责定向光照着色，
    // MakeAtomGroundDisc 负责图元烘焙与图集挂接。
    internal static partial class CombatFxArt
    {
        private static Sprite _atomGroundDisc;

        /// <summary>
        /// 地面盘片原语取图入口（96×96，EnsureInit 惰性初始化，走图集烘焙）。
        /// 本轮仅交付原语与取图入口，不挂任何条目 / 系别演出。
        /// </summary>
        internal static Sprite AtomGroundDisc { get { EnsureInit(); return _atomGroundDisc; } }

        // 盘片几何常量：归一化坐标口径与 DPolar 一致（中心原点，x/y ∈ [-1,1]）。
        private const float DiscRadiusX = 0.92f;   // 椭圆半宽（横向近满幅）
        private const float DiscRadiusY = 0.34f;   // 椭圆半高（压扁比 ry/rx ≈ 0.37，模拟俯视透视压缩）
        private const float DiscEdgeSoft = 0.10f;  // 边缘平滑 falloff 半宽（归一化椭圆距离 q）

        /// <summary>
        /// 固定方向光：屏幕空间 2D 方向，光源在左上。
        /// 像素 y 向下递增，故亮部位于 dy&lt;0（上方）、dx&lt;0（左方）一侧；
        /// 方向角 = Mathf.Atan2(LightDir.y, LightDir.x) ≈ -109°（自 +x 轴逆时针）。
        /// #428 定向光照体积着色复用此方向与下面的 Lambert 投影口径。
        /// </summary>
        internal static Vector2 GroundDiscLightDir { get; } = new Vector2(-0.35f, -1f).normalized;

        /// <summary>
        /// 椭圆距离场覆盖度（对外几何入口）：q = sqrt((dx/rx)² + (dy/ry)²)，q≤1 在盘内；
        /// 边缘按 DiscEdgeSoft 平滑 falloff，盘内恒为 1。
        /// #429 接触投影可复用同一 SDF 与边缘口径压印阴影椭圆。
        /// </summary>
        internal static float GroundDiscCoverage(float dx, float dy)
            => EllipseCoverage(dx, dy, DiscRadiusX, DiscRadiusY, DiscEdgeSoft);

        private static float EllipseCoverage(float dx, float dy, float rx, float ry, float edgeSoft)
        {
            float q = Mathf.Sqrt((dx * dx) / (rx * rx) + (dy * dy) / (ry * ry));
            return Mathf.Clamp01(1f - (q - 1f) / Mathf.Max(1e-4f, edgeSoft));
        }

        // 盘片像素着色：固定方向光的线性渐变；亮度 / 颗粒 / 暖偏口径对齐 Shading.cs 既有像素。
        // dx/dy 为 DPolar 归一化坐标，无需再传画布宽高。
        private static Color32 DiscShadePixel(int x, int y, float dx, float dy, float coverage)
        {
            if (coverage <= 0.004f) return new Color32(255, 255, 255, 0);

            // Lambert 方向投影：dot(盘片平面坐标, 光源方向) 归一到 [0,1]，左上亮、右下暗。
            float lambert = 0.5f + 0.5f * (dx * GroundDiscLightDir.x + dy * GroundDiscLightDir.y);

            // 椭圆归一化距离，用于盘心提亮 / 边缘压暗（走向同 Shading.cs 的 core→rim）。
            float q = Mathf.Sqrt((dx * dx) / (DiscRadiusX * DiscRadiusX) + (dy * dy) / (DiscRadiusY * DiscRadiusY));
            float core = Mathf.Lerp(1.18f, 0.74f, Mathf.Clamp01(q));

            float lum = Mathf.Lerp(0.72f, 1.18f, lambert);
            lum = Mathf.Min(lum, core); // 边缘亮度不超过 core 压暗曲线

            // 颗粒公式与幅度对齐 CelShadePixel（±0.03）。
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            lum = Mathf.Clamp(lum + grain, 0.60f, 1.35f);

            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.74f, 1.18f, lum));
            byte r = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(0.88f, 1.06f, warm), 0f, 255f);
            byte g = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(0.95f, 1.02f, warm), 0f, 255f);
            byte b = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(1.16f, 0.90f, warm), 0f, 255f);
            return new Color32(r, g, b, (byte)(coverage * 255f));
        }

        // 烘焙入口：与 MakeAtom* 同口径（96×96），PPU 按 96 设计宽折算，走图集 PackSprite。
        private static Sprite MakeAtomGroundDisc(int w, int h)
        {
            int n = w * h;
            Color32[] px = new Color32[n];
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    DPolar(x, y, w, h, out float dx, out float dy, out float _, out float _);
                    float coverage = GroundDiscCoverage(dx, dy);
                    px[row + x] = DiscShadePixel(x, y, dx, dy, coverage);
                }
            }
            return PackSprite(px, w, h, DesignPpu(96, w), FilterMode.Bilinear);
        }
    }
}
