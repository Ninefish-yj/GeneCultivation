using UnityEngine;

namespace Code.Combat.Fx
{
    // #428 定向光照体积（柔光球 / 体积雾团）烘焙原语。
    // 纯 2D 像素烘焙：几何为归一化圆形距离场 + 平滑 falloff，“体积感”只由距离场衰减 + 定向明暗表达；
    // 不引入任何真 3D 场景 API（无 Mesh / MeshFilter / MeshRenderer / 3D 相机 / 世界坐标 3D 变换）。
    // 单一职责分层：LightVolumeCoverage / LightVolumeRadius01 负责距离场几何，
    // LightVolumeLambert 负责方向光投影入口，VolumeShadePixel 负责像素着色，
    // MakeAtomLightVolume 负责图元烘焙与图集挂接。
    internal static partial class CombatFxArt
    {
        private static Sprite _atomLightVolume;

        /// <summary>
        /// 定向光照体积原语取图入口（96×96，EnsureInit 惰性初始化，走图集烘焙）。
        /// 本轮仅交付原语与取图入口，不挂任何条目 / 系别演出。
        /// </summary>
        internal static Sprite AtomLightVolume { get { EnsureInit(); return _atomLightVolume; } }

        // 体积几何常量：归一化坐标口径与 DPolar 一致（中心原点，x/y ∈ [-1,1]）。
        private const float VolumeRadius = 0.88f;    // 体积团块归一化半径（近满幅，略收于 #427 盘片 0.92）
        private const float VolumeEdgeSoft = 0.16f;  // 边缘平滑 falloff 半宽（归一化半径），比盘片更柔以贴合雾团边缘

        /// <summary>
        /// 固定方向光：复用 #427 GroundDiscLightDir（屏幕空间 2D 方向，光源在左上）。
        /// 只读别名，方向单一来源仍在 #427；#429 / #430 复用本入口即可。
        /// </summary>
        internal static Vector2 LightVolumeLightDir => GroundDiscLightDir;

        /// <summary>
        /// 圆形距离场覆盖度（对外几何入口）：r = sqrt(dx² + dy²)，r≤VolumeRadius 在团内；
        /// 边缘按 VolumeEdgeSoft 平滑 falloff，团内恒为 1。
        /// #429 接触投影可复用同一 SDF 压印柔边阴影团（可压扁 / 偏移后再取覆盖度）。
        /// </summary>
        internal static float LightVolumeCoverage(float dx, float dy)
        {
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(1f - (r - VolumeRadius) / Mathf.Max(1e-4f, VolumeEdgeSoft));
        }

        /// <summary>
        /// 归一化径向深度（对外几何入口）：r01 = clamp01(r / VolumeRadius)，团心 0、边缘 1；
        /// #430 纵深分层可按 r01 取层深 / 叠透明，无需重算距离场。
        /// </summary>
        internal static float LightVolumeRadius01(float dx, float dy)
        {
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(r / Mathf.Max(1e-4f, VolumeRadius));
        }

        /// <summary>
        /// Lambert 方向投影（对外着色入口）：dot(平面坐标, 光源方向) 归一到 [0,1]；
        /// 传任意方向即可复用于其它体积 / 团块着色。lightDir 需已归一化。
        /// </summary>
        internal static float LightVolumeLambert(float dx, float dy, Vector2 lightDir)
            => 0.5f + 0.5f * (dx * lightDir.x + dy * lightDir.y);

        /// <summary>
        /// Lambert 投影便捷重载：使用本体积固定方向光 LightVolumeLightDir。
        /// </summary>
        internal static float LightVolumeLambert(float dx, float dy)
            => LightVolumeLambert(dx, dy, LightVolumeLightDir);

        // 体积像素着色：固定方向光明暗渐变 + 径向 core→rim 压暗；
        // 亮度 / 颗粒 / 暖偏 / 透明阈值口径对齐 Shading.cs 既有像素与 #427 盘片。
        // dx/dy 为 DPolar 归一化坐标，无需再传画布宽高。
        private static Color32 VolumeShadePixel(int x, int y, float dx, float dy, float coverage)
        {
            if (coverage <= 0.004f) return new Color32(255, 255, 255, 0);

            // Lambert 方向投影：左上朝光、右下背光。
            float lambert = LightVolumeLambert(dx, dy);

            // 归一化径向距离，用于团心提亮 / 边缘压暗（走向同 #427 与 Shading.cs 的 core→rim）。
            float r01 = LightVolumeRadius01(dx, dy);
            float core = Mathf.Lerp(1.16f, 0.70f, r01);

            float lum = Mathf.Lerp(0.58f, 1.14f, lambert);
            lum = Mathf.Min(lum, core); // 边缘亮度不超过 core 压暗曲线

            // 颗粒公式与幅度对齐 #427 / CelShadePixel（±0.03）。
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            lum = Mathf.Clamp(lum + grain, 0.56f, 1.32f);

            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.70f, 1.14f, lum));
            byte r = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(0.88f, 1.06f, warm), 0f, 255f);
            byte g = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(0.95f, 1.02f, warm), 0f, 255f);
            byte b = (byte)Mathf.Clamp(255f * lum * Mathf.Lerp(1.16f, 0.90f, warm), 0f, 255f);
            return new Color32(r, g, b, (byte)(coverage * 255f));
        }

        // 烘焙入口：与 MakeAtom* 同口径（96×96），PPU 按 96 设计宽折算，走图集 PackSprite。
        private static Sprite MakeAtomLightVolume(int w, int h)
        {
            int n = w * h;
            Color32[] px = new Color32[n];
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    DPolar(x, y, w, h, out float dx, out float dy, out float _, out float _);
                    float coverage = LightVolumeCoverage(dx, dy);
                    // 团块起伏：低频 Fbm 轻微调制覆盖度，柔边球体 → 体积雾团；几何 SDF 入口保持纯距离场。
                    float clump = 0.80f + 0.20f * Fbm(dx * 3f + 2f, dy * 3f + 5f, 3);
                    coverage = Mathf.Clamp01(coverage * clump);
                    px[row + x] = VolumeShadePixel(x, y, dx, dy, coverage);
                }
            }
            return PackSprite(px, w, h, DesignPpu(96, w), FilterMode.Bilinear);
        }
    }
}
