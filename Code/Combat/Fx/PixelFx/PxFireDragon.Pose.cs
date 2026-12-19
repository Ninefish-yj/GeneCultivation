using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙动作编排（400×400 画布，6.0s / 30fps / 180 帧循环）：
    /// 0%–16% 预备蓄势：地面法阵纹+焰环亮起，火星/能量向内汇聚，龙隐于阵心；
    /// 16%–32% 盘龙起势：龙沿 S 弧从焰环中“龙首→龙尾”灼烧显现盘旋升起，螺旋火卷与碎石环绕上升；
    /// 32%–46% 升龙冲刺：蓄势下蹲后沿大弧急速上挑，整体旋转近 60° 头朝上尾拖曳，月牙焰刃弧线+残影+拖尾；
    /// 46%–65% 顶点爆发/盘踞龙吟：急停 squash 0.92→弹起 1.06，顶部爆燃云团炸开、双冲击波环、碎石飞溅、震屏，
    ///            随后定帧蓄力（龙身微胀、口前聚能光球增大）；
    /// 65%–86% 喷息：聚能起口，手绘火流沿口→右下伸展摆动，前端爆燃成扇形火墙+云团+冲击环；
    /// 86%–100% 余波消散：沿龙身尾→头灼烧溶解，余烬飘散，地面法阵余光渐熄。
    /// 节奏曲线：蓄力慢、冲刺快、顶点定帧、消散缓（分段 smoothstep 关键帧 + 蓄力/弹起胀缩曲线）。
    /// </summary>
    public sealed partial class PxFireDragon
    {
        private const float PivotX = (AW - 1) * 0.5f;   // 立绘中心（绕此旋转/缩放）
        private const float PivotY = (AH - 1) * 0.5f;
        private const float TailLX = 38f;              // 尾部锚点（立绘内坐标，用于拖尾火带）
        private const float TailLY = 205f;

        private struct Pose
        {
            public float X, Y, Rot, Sx, Sy;
            public bool Visible;
        }

        // 姿态关键帧：u, 中心X, 中心Y, 旋转(rad, 正=顺时针), 缩放
        private static readonly float[] KfU = { 0.000f, 0.095f, 0.125f, 0.163f, 0.195f, 0.222f, 0.258f, 0.286f, 0.325f, 0.375f, 0.425f, 0.458f, 0.500f, 0.540f, 0.600f, 0.650f, 0.672f, 0.720f, 0.800f, 0.845f, 0.880f, 1.000f };
        private static readonly float[] KfX = { 116.200f, 111.300f, 156.800f, 68.700f, 55.600f, 335.100f, 335.100f, 320.300f, 84.800f, 92.400f, 83.800f, 164.500f, 165.600f, 123.500f, 238.600f, 238.900f, 243.300f, 233.300f, 235.000f, 286.500f, 183.300f, 190.200f };
        private static readonly float[] KfY = { 373.100f, 372.600f, 472.200f, 189.600f, 184.900f, 298.600f, 298.600f, 259.700f, 231.800f, 239.100f, 201.500f, 126.800f, 122.600f, 98.700f, 199.900f, 201.400f, 217.800f, 208.900f, 209.900f, 166.200f, 181.600f, 175.000f };
        private static readonly float[] KfR = { 0.00f, 0.00f, -0.06f, -0.10f, -0.08f, 0.05f, 0.05f, 0.08f, -0.42f, -0.62f, -0.52f, -0.12f, -0.08f, 0.00f, 0.00f, 0.00f, -0.04f, 0.00f, 0.00f, -0.04f, -0.14f, -0.22f };
        private static readonly float[] KfS = { 0.680f, 0.680f, 0.647f, 0.681f, 0.724f, 0.600f, 0.600f, 0.675f, 0.510f, 0.514f, 0.528f, 0.663f, 0.675f, 0.579f, 0.500f, 0.500f, 0.500f, 0.500f, 0.500f, 0.721f, 0.760f, 0.720f };

        /// <summary>按时间比例 u(0..1) 求姿态：分段 smoothstep 插值 + 升龙顶点 squash/弹起 + 蓄力/喷息起口胀缩。</summary>
        private Pose EvalPose(float u)
        {
            u = Clamp01(u);
            int n = KfU.Length;
            float px = KfX[n - 1], py = KfY[n - 1], rot = KfR[n - 1], sc = KfS[n - 1];
            if (u <= KfU[0])
            {
                px = KfX[0]; py = KfY[0]; rot = KfR[0]; sc = KfS[0];
            }
            else
            {
                for (int i = 0; i < n - 1; i++)
                {
                    if (u > KfU[i + 1]) continue;
                    float k = Smooth((u - KfU[i]) / (KfU[i + 1] - KfU[i]));
                    px = KfX[i] + (KfX[i + 1] - KfX[i]) * k;
                    py = KfY[i] + (KfY[i + 1] - KfY[i]) * k;
                    rot = KfR[i] + (KfR[i + 1] - KfR[i]) * k;
                    sc = KfS[i] + (KfS[i + 1] - KfS[i]) * k;
                    break;
                }
            }
            // 升龙顶点急停：squash 压缩 0.92 → 弹起 1.06
            float squash = Win(u, 0.412f, 0.446f, 0.450f, 0.466f);
            float rebound = Win(u, 0.466f, 0.490f, 0.500f, 0.534f);
            float sy = 1f - 0.08f * squash + 0.06f * rebound;
            float sx = 1f + 0.04f * squash - 0.04f * rebound;
            // 盘踞蓄力（龙身/龙首微胀）+ 喷息起口顶一下
            float swell = Win(u, 0.545f, 0.605f, 0.640f, 0.664f);
            float kick = Win(u, 0.650f, 0.670f, 0.682f, 0.715f);
            float scMul = 1f + 0.055f * swell + 0.035f * kick;
            // 蓄势下蹲（起势前轻压）+ 喷息后段后坐上扬
            float crouch = Win(u, 0.200f, 0.228f, 0.240f, 0.262f);
            float rise = Win(u, 0.845f, 0.885f, 0.925f, 0.990f);

            Pose p;
            p.X = px;
            p.Y = py + 5f * crouch - 5f * rise;
            p.Rot = rot - 0.06f * rise;
            p.Sx = sc * sx * scMul * (1f + 0.03f * crouch);
            p.Sy = sc * sy * scMul * (1f - 0.05f * crouch);
            p.Visible = true;
            return p;
        }

        /// <summary>把立绘内局部坐标 (lx,ly) 变换到画布坐标。</summary>
        private static void PoseToCanvas(Pose ps, float lx, float ly, out float cx, out float cy)
        {
            float dx = (lx - PivotX) * ps.Sx;
            float dy = (ly - PivotY) * ps.Sy;
            float c = (float)Math.Cos(ps.Rot), s = (float)Math.Sin(ps.Rot);
            cx = ps.X + dx * c - dy * s;
            cy = ps.Y + dx * s + dy * c;
        }

        /// <summary>画布坐标逆变换回立绘像素下标（最近邻），超出立绘范围返回 false。</summary>
        private static bool CanvasToArt(Pose ps, float cx, float cy, out int ax, out int ay)
        {
            float dx = cx - ps.X, dy = cy - ps.Y;
            float c = (float)Math.Cos(ps.Rot), s = (float)Math.Sin(ps.Rot);
            float rx = dx * c + dy * s;
            float ry = -dx * s + dy * c;
            ax = (int)Math.Floor(rx / ps.Sx + PivotX);
            ay = (int)Math.Floor(ry / ps.Sy + PivotY);
            return ax >= 0 && ay >= 0 && ax < AW && ay < AH;
        }

        /// <summary>姿态下立绘在画布上的包围盒（含 1px 余量）。</summary>
        private static void GetBBox(Pose ps, out int x0, out int y0, out int x1, out int y1)
        {
            float hw = AW * 0.5f * Math.Abs(ps.Sx), hh = AH * 0.5f * Math.Abs(ps.Sy);
            float c = Math.Abs((float)Math.Cos(ps.Rot)), s = Math.Abs((float)Math.Sin(ps.Rot));
            float ex = c * hw + s * hh, ey = s * hw + c * hh;
            x0 = (int)Math.Floor(ps.X - ex) - 1;
            x1 = (int)Math.Ceiling(ps.X + ex) + 1;
            y0 = (int)Math.Floor(ps.Y - ey) - 1;
            y1 = (int)Math.Ceiling(ps.Y + ey) + 1;
        }
    }
}