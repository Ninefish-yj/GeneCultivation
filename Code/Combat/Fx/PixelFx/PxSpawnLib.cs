using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// spawn（召唤与消亡）分片公共件：内联角色掩膜（HERO2 24×38 ASCII 位图）与主体像素/轮廓构建，
    /// 以及本片特效共用的小画法。对应上游 fx/spawn/_lib.js 的 bodyOf / rimOf。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 位图与灰度阶梯。
    /// </summary>
    public static class PxSpawnLib
    {
        /// <summary>HERO2 24×38 ASCII 位图；脚在 (0,0)，左上角局部坐标 x=-12、y=-38。</summary>
        public static readonly string[] Hero2 =
        {
            "...........kkk..........",
            "..........kAABk.........",
            ".........kAAABJk........",
            ".........kABBJJk........",
            ".........kBBBJCDk.......",
            ".........kBCJDDDk.......",
            ".........kkJJJDk........",
            ".......kkkkABBJCkk......",
            "......kAABCJBCCCkDk.....",
            "......kABBCJCCCmDkDk....",
            "......kBBCDDJCDDDkDk....",
            "......kABCDJDDDDDkk.....",
            ".....kAABDkDDDDJkk......",
            ".....kABCDkDDJJGkk......",
            ".....kABCkJJJGGGkk......",
            "....kJJCDkFFFGGGk.......",
            "....kAJJDkJJJGGGk.......",
            "....kJCJJkABBJGGk.......",
            ".....kJCCkBBCDJJJk......",
            ".....kCCCJBBCDJJDk......",
            ".....kCCCDJCCDkJDDk.....",
            "......kCDDJBCDkDDDk.....",
            ".......kDJJJCDkDDDkk....",
            ".......kJBCJCDkDDDkk....",
            ".......kBDJBCDkCDDkk....",
            "........kJJBCDkCDDk.....",
            "........kBBBCDkCCDDk....",
            "........kBBBCDkCCDDk....",
            ".........kBBCDkJDDDk....",
            "........kBJJJJkCJJJk....",
            "........kBBCCDkCCDDk....",
            "........kBBCDDkCDDk.....",
            "........kBBCDkCCDDk.....",
            "........kBCCDkCCDDk.....",
            "........kBCDDkCDDDk.....",
            ".......kJBCJkkkDJkkkk...",
            ".......kAJJAAAAkCCCCCk..",
            "........kkkkkkkkkkkkk...",
        };

        public const int MaskW = 24;
        public const int MaskH = 38;

        /// <summary>掩膜内 (mx,my) 是否有像素。局部坐标 mx∈[-11,12]、my∈[-37,0]。</summary>
        public static bool On(int mx, int my)
        {
            if (mx < -MaskW / 2 || mx > MaskW / 2 - 1 || my < -MaskH + 1 || my > 0) return false;
            int x = mx + MaskW / 2;
            int y = my + MaskH - 1;
            return Hero2[y][x] != '.';
        }

        /// <summary>单个主体像素记录：局部/世界坐标、自身颜色、是否轮廓边。</summary>
        public sealed class BodyPixel
        {
            public int Mx, My;
            public float X, Y;
            public uint Col;
            public bool Edge;
            /// <summary>脱落/点燃次序键（disintegrate/dissolve-burn 用）。</summary>
            public float Key;
            /// <summary>是否已脱落（disintegrate/dissolve-burn 用）。</summary>
            public bool Gone;
        }

        /// <summary>
        /// 由内联掩膜构建主体像素表（对应上游 bodyOf）。Mx/My 为 0 基网格坐标（0..W-1、0..Hh-1），
        /// X/Y 为相对脚位的局部坐标（脚在 0,0）；无自有像素时按调色板 C 取灰度阶梯（lit 在上、深在下）。
        /// </summary>
        public static System.Collections.Generic.List<BodyPixel> BuildBody(uint[] C)
        {
            var list = new System.Collections.Generic.List<BodyPixel>();
            int n = C.Length;
            for (int gMy = 0; gMy < MaskH; gMy++)
                for (int gMx = 0; gMx < MaskW; gMx++)
                {
                    int mx = gMx - MaskW / 2, my = gMy - MaskH;
                    if (!On(mx, my)) continue;
                    float v = (my + MaskH) / (float)MaskH;
                    int ci = Math.Max(1, Math.Min(n - 2,
                        (int)Math.Round((n - 2) * (0.85f - v * 0.5f))));
                    bool edge = !On(mx - 1, my) || !On(mx + 1, my) || !On(mx, my - 1) || !On(mx, my + 1);
                    list.Add(new BodyPixel { Mx = gMx, My = gMy, X = mx, Y = my, Col = C[ci], Edge = edge });
                }
            return list;
        }

        /// <summary>轮廓邻域（4 邻居外的掩膜外格点），对应上游 rimOf。Mx/My 为网格坐标（可含 -1、W）。</summary>
        public static System.Collections.Generic.List<BodyPixel> BuildRim(System.Collections.Generic.List<BodyPixel> body)
        {
            var outL = new System.Collections.Generic.List<BodyPixel>();
            for (int gMy = -1; gMy <= MaskH; gMy++)
                for (int gMx = -1; gMx <= MaskW; gMx++)
                {
                    int mx = gMx - MaskW / 2, my = gMy - MaskH;
                    bool on = On(mx, my);
                    if (on) continue;
                    bool near = On(mx - 1, my) || On(mx + 1, my) || On(mx, my - 1) || On(mx, my + 1);
                    if (near) outL.Add(new BodyPixel { Mx = gMx, My = gMy, X = mx, Y = my, Col = 0u, Edge = false });
                }
            return outL;
        }
    }
}
