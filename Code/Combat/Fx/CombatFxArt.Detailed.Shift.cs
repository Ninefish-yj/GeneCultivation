// ============================================================
// 文件: CombatFxArt.Detailed.Shift.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 位移/瞬移专用的「断口环」程序化图元（三档）。
//
// 为什么单独做一套：位移的落点涟漪不需要"一整张素材"，
//   它要的是「一圈有硬缺口的环 + 几道径向刻线」这种几何读数。
//   用 Ring() 那种均匀细环会显得太"平"，用帧书又太贵（落点每 0.6s 就有一次）。
//   所以这里直接按极坐标画：
//     · variant 0：主环，3 条硬缺口 + 12 道外缘刻线（与缺口同步断）
//     · variant 1：内环，5 条缺口错位 + 8 道短刻线（第二层扩散）
//     · variant 2：外淡环，6 段短弧（贴地压扁后做"远处余波"）
//   只输出 alpha，颜色仍由粒子 Grad 控制；中心 r<0.05 留空，落点要站人。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite[] _shiftRings;

        /// <summary>位移断口环：[0] 主环、[1] 内环、[2] 外淡环。</summary>
        internal static Sprite[] ShiftRings { get { EnsureInit(); return _shiftRings; } }

        /// <summary>
        /// 缺口门控：把整圈按 pCount 等分，每段中心挖掉半角 pHalf 的硬缺口。
        /// 返回 1 = 实体、0 = 缺口；边缘留 0.03 的渐入避免锯齿过硬。
        /// </summary>
        private static float ShiftGap(float pAng, int pCount, float pRot, float pHalf)
        {
            float step = Mathf.PI * 2f / pCount;
            float k = Mathf.Repeat(pAng - pRot, step) - step * 0.5f;
            float d = Mathf.Abs(k);
            return Mathf.Clamp01((d - pHalf) / 0.03f);
        }

        /// <summary>等分短弧：每段占 pSeg 比例，返回该角度是否落在弧段内（软边）。</summary>
        private static float ShiftArc(float pAng, int pCount, float pRot, float pSeg)
        {
            float t = Mathf.Repeat(pAng / (Mathf.PI * 2f) * pCount + pRot, 1f);
            return Mathf.Clamp01(1f - Mathf.Abs(t - 0.5f) / Mathf.Max(0.02f, pSeg * 0.5f));
        }

        private static float ShiftRingAlpha(int x, int y, int w, int h, int pVariant)
        {
            DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
            if (r > 1f || r < 0.05f) return 0f;

            float a = 0f;
            switch (pVariant)
            {
                case 0:
                {
                    // 环体带极轻微的角向抖动：像素级看是"被撕过的边"，不是描圆的线
                    float jag = 1f + 0.011f * Mathf.Sin(ang * 23f) + 0.006f * Mathf.Sin(ang * 51f);
                    float gate = ShiftGap(ang, 3, 0.55f, 0.150f);
                    a = Mathf.Max(a, DBand(r, 0.720f * jag, 0.052f) * gate);
                    a = Mathf.Max(a, DBand(r, 0.720f * jag, 0.078f) * gate * 0.18f);   // 环外柔光
                    // 内副环：缺口错开 1/3 圈，细一半
                    float gate2 = ShiftGap(ang, 3, 0.55f + 1.05f, 0.105f);
                    a = Mathf.Max(a, DBand(r, 0.505f * jag, 0.022f) * gate2 * 0.62f);
                    // 12 道外缘刻线：角窗口恒宽才是"放射状刻线"（余弦幂那种会歪成椭圆斑）
                    float tick = ShiftArc(ang, 12, 0f, 0.200f);
                    a = Mathf.Max(a, DBand(r, 0.864f, 0.044f) * tick * gate * 0.60f);
                    break;
                }
                case 1:
                {
                    float gate = ShiftGap(ang, 5, 0.20f, 0.115f);
                    a = Mathf.Max(a, DBand(r, 0.620f, 0.032f) * gate);
                    // 外圈极细，缺口旋到另一处
                    float gate2 = ShiftGap(ang, 5, 0.20f + 1.256f, 0.090f);
                    a = Mathf.Max(a, DBand(r, 0.865f, 0.012f) * gate2 * 0.62f);
                    // 8 道短刻线，落在两环之间
                    float tick = ShiftArc(ang, 8, 0.5f, 0.220f);
                    a = Mathf.Max(a, DBand(r, 0.740f, 0.038f) * tick * gate * 0.72f);
                    break;
                }
                default:
                {
                    // 外淡环整圈不断：余波不该有方向感
                    a = Mathf.Max(a, DBand(r, 0.900f, 0.018f) * 0.55f);
                    a = Mathf.Max(a, DBand(r, 0.900f, 0.050f) * 0.14f);
                    // 6 段短弧（radial 0.70），缺口处由弧段本身表达
                    a = Mathf.Max(a, DBand(r, 0.700f, 0.024f) * ShiftArc(ang, 6, 0.08f, 0.52f) * 0.85f);
                    break;
                }
            }
            return Mathf.Clamp01(a);
        }

        private static Sprite[] MakeShiftRings(int pSize)
        {
            return new[]
            {
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 0)),
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 1)),
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 2))
            };
        }
    }
}
