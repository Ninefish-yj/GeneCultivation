using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomainField 的分册：雷系 9 领域各自的内场专属母题（画在 96×72 逻辑格上，整格硬边）。
    // 母题由分叉折线电弧、节点、索环、云团块、脉纹、焦痕、天柱、归朝射线承担，不拿椭圆盘 / 光斑撑场面；
    // 与盘沿(Rim)、环带阵纹(Motif)、气象(Weather) 分层叠加，避免 9 域同图。
    public abstract partial class PxTechDomainField
    {
        /// <summary>雷系内场专属母题编号（与 sprite_282..290 一一对应）。</summary>
        protected enum PxThunderFieldMotif
        {
            /// <summary>282 电弧指小域：指尖短触筋弧（分叉细脉贴向躯干）。</summary>
            NerveArc = 0,
            /// <summary>283 坠雷域：天降竖直雷柱 + 落点爆开。</summary>
            DropBolt = 1,
            /// <summary>284 串电域：三节点折线串联。</summary>
            ChainNodes = 2,
            /// <summary>285 缚索域：索环交叉缠缚阵心。</summary>
            BindLash = 3,
            /// <summary>286 雷云域：压顶云团 + 下垂雨电。</summary>
            StormCloud = 4,
            /// <summary>287 雷脉域：中脉 + 两侧分叉护脉纹。</summary>
            VeinLines = 5,
            /// <summary>288 雷痕域：脚下分叉电焦痕。</summary>
            StepScar = 6,
            /// <summary>289 雷柱域：中央天柱雷柱 + 两侧细电。</summary>
            Pillar = 7,
            /// <summary>290 万雷朝宗域：众雷自四外向心归朝。</summary>
            LordRays = 8,
        }

        /// <summary>本域的雷系内场母题（非雷系域保持默认 0 = 不画）。</summary>
        protected virtual PxThunderFieldMotif ThunderMotif { get { return 0; } }

        /// <summary>内场母题分发：按 <see cref="ThunderMotif"/> 落到对应的雷系母题画家。</summary>
        private void PaintThunderInner(float k, bool hot)
        {
            switch (ThunderMotif)
            {
                case PxThunderFieldMotif.NerveArc: PaintNerveArc(k, hot); break;
                case PxThunderFieldMotif.DropBolt: PaintDropBolt(k, hot); break;
                case PxThunderFieldMotif.ChainNodes: PaintChainNodes(k, hot); break;
                case PxThunderFieldMotif.BindLash: PaintBindLash(k, hot); break;
                case PxThunderFieldMotif.StormCloud: PaintStormCloud(k, hot); break;
                case PxThunderFieldMotif.VeinLines: PaintVeinLines(k, hot); break;
                case PxThunderFieldMotif.StepScar: PaintStepScar(k, hot); break;
                case PxThunderFieldMotif.Pillar: PaintPillar(k, hot); break;
                case PxThunderFieldMotif.LordRays: PaintLordRays(k, hot); break;
            }
        }

        // ================= 网格电弧工具 =================

        /// <summary>逻辑格上的一道分叉折线电弧：先铺紫晕层、再走白芯层；逐段确定性偏折。</summary>
        private void BoltGrid(float x0, float y0, float x1, float y1, float k, bool hot,
            int halo, int core, int segs = 5)
        {
            if (k <= 0.02f) return;
            for (int s = 0; s <= segs; s++)
            {
                float u = s / (float)segs;
                float jx = (H2(s, 7) - 0.5f) * 3.0f;
                float jy = (H2(s, 13) - 0.5f) * 3.0f;
                float x = x0 + (x1 - x0) * u + jx * (s == 0 || s == segs ? 0.2f : 1f);
                float y = y0 + (y1 - y0) * u + jy * (s == 0 || s == segs ? 0.2f : 1f);
                PutF(x, y, Hot(halo, hot));
                if (s % 2 == 0) PutF(x + 0.5f, y, Hot(core, hot));
            }
        }

        /// <summary>格上亮节点（紫托 + 白芯）。</summary>
        private void NodeGrid(float x, float y, bool hot, bool big = false)
        {
            PutF(x, y, Hot(CiVerm, hot));
            PutF(x, y, Hot(CiLyel, hot));
            if (big)
            {
                PutF(x - 1f, y, Hot(CiOrange, hot));
                PutF(x + 1f, y, Hot(CiOrange, hot));
                PutF(x, y - 1f, Hot(CiOrange, hot));
                PutF(x, y + 1f, Hot(CiOrange, hot));
            }
        }

        // ================= 九条雷系母题 =================

        /// <summary>282 触筋：一道短弧自左上斜贴阵心，两条细脉分叉贴走。</summary>
        private void PaintNerveArc(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            BoltGrid(cx - 16f, cy - 12f, cx + 10f, cy - 2f, k, hot, CiVerm, CiLyel, 5);
            BoltGrid(cx - 8f, cy - 9f, cx + 12f, cy - 6f, k * 0.7f, hot, CiVerm, CiOrange, 4);
            BoltGrid(cx - 4f, cy - 4f, cx + 12f, cy - 10f, k * 0.6f, hot, CiRed, CiOrange, 4);
            NodeGrid(cx + 10f, cy - 2f, hot);
        }

        /// <summary>283 坠雷：竖直雷柱自顶贯到阵心，落点一圈爆开短芒。</summary>
        private void PaintDropBolt(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            BoltGrid(cx, cy - 20f, cx, cy - 2f, k, hot, CiVerm, CiWhite, 6);
            BoltGrid(cx - 3f, cy - 18f, cx - 3f, cy - 4f, k * 0.5f, hot, CiRed, CiOrange, 4);
            BoltGrid(cx + 3f, cy - 18f, cx + 3f, cy - 4f, k * 0.5f, hot, CiRed, CiOrange, 4);
            // 落点爆芒：六向短折线
            for (int i = 0; i < 6; i++)
            {
                float a = i * (float)Math.PI / 3f + 0.2f;
                float rx = cx + (float)Math.Cos(a) * 9f;
                float ry = cy + (float)Math.Sin(a) * 4f;
                BoltGrid(cx, cy, rx, ry, k * 0.7f, hot, CiVerm, CiOrange, 3);
            }
            NodeGrid(cx, cy, hot, true);
        }

        /// <summary>284 串电：三节点横向串起，节点间折线通电。</summary>
        private void PaintChainNodes(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            float[][] nodes =
            {
                new[] { cx - 16f, cy - 4f }, new[] { cx, cy - 9f }, new[] { cx + 16f, cy - 4f }
            };
            for (int i = 0; i < nodes.Length - 1; i++)
                BoltGrid(nodes[i][0], nodes[i][1], nodes[i + 1][0], nodes[i + 1][1], k, hot, CiVerm, CiLyel, 5);
            foreach (var n in nodes) NodeGrid(n[0], n[1], hot, true);
        }

        /// <summary>285 缚索：两道索弧交叉缠住阵心，链节亮珠沿索排布。</summary>
        private void PaintBindLash(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            BoltGrid(cx - 13f, cy - 11f, cx + 13f, cy - 3f, k, hot, CiVerm, CiOrange, 6);
            BoltGrid(cx + 13f, cy - 11f, cx - 13f, cy - 3f, k, hot, CiVerm, CiOrange, 6);
            BoltGrid(cx - 11f, cy - 3f, cx + 11f, cy - 3f, k * 0.7f, hot, CiRed, CiLyel, 5);
            for (int i = 0; i < 5; i++)
            {
                float u = (i + 0.5f) / 5f;
                NodeGrid(cx - 13f + 26f * u, cy - 11f + 8f * u, hot);
                NodeGrid(cx + 13f - 26f * u, cy - 11f + 8f * u, hot);
            }
            NodeGrid(cx, cy - 6f, hot, true);
        }

        /// <summary>286 雷云：压顶云团块面 + 三道下垂雨电。</summary>
        private void PaintStormCloud(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            float top = cy - 16f;
            // 五瓣云块：中瓣最高、两侧收矮
            float[][] lobes =
            {
                new[] { cx - 12f, top + 3f, 5f }, new[] { cx - 6f, top, 6f }, new[] { cx, top - 2f, 7f },
                new[] { cx + 6f, top, 6f }, new[] { cx + 12f, top + 3f, 5f }
            };
            foreach (var lb in lobes)
                for (int gx = (int)(lb[0] - lb[2]); gx <= (int)(lb[0] + lb[2]); gx++)
                    for (int gy = (int)lb[1]; gy <= (int)(lb[1] + 5f); gy++)
                    {
                        float dx = (gx - lb[0]) / lb[2], dy = (gy - lb[1]) / 3f;
                        if (dx * dx + dy * dy <= 1f) PutF(gx, gy, Hot(CiSoilL, hot));
                    }
            // 云腹亮缘
            for (int gx = (int)(cx - 13f); gx <= (int)(cx + 13f); gx++)
                PutF(gx, top + 5f, Hot(CiOrange, hot));
            // 下垂雨电三道
            for (int i = 0; i < 3; i++)
            {
                float rx = cx - 8f + i * 8f;
                BoltGrid(rx, top + 6f, rx + 2f, cy - 2f, k * 0.8f, hot, CiRed, CiLyel, 4);
            }
        }

        /// <summary>287 雷脉：中脉竖直，左右各两分叉护脉纹。</summary>
        private void PaintVeinLines(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            BoltGrid(cx, cy - 13f, cx, cy + 4f, k, hot, CiVerm, CiLyel, 6);
            for (int i = 0; i < 2; i++)
            {
                float y = cy - 9f + i * 6f;
                BoltGrid(cx, y, cx - 10f, y + 4f, k * 0.8f, hot, CiRed, CiOrange, 4);
                BoltGrid(cx, y, cx + 10f, y + 4f, k * 0.8f, hot, CiRed, CiOrange, 4);
            }
            NodeGrid(cx, cy - 13f, hot);
            NodeGrid(cx, cy + 4f, hot);
        }

        /// <summary>288 雷痕：地面线附近分叉电焦痕，三向铺开。</summary>
        private void PaintStepScar(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy + 2f;
            BoltGrid(cx - 14f, cy, cx + 14f, cy - 1f, k, hot, CiVerm, CiOrange, 6);
            BoltGrid(cx - 6f, cy, cx - 12f, cy - 5f, k * 0.7f, hot, CiRed, CiLyel, 3);
            BoltGrid(cx + 2f, cy, cx + 8f, cy - 5f, k * 0.7f, hot, CiRed, CiLyel, 3);
            BoltGrid(cx + 8f, cy, cx + 13f, cy + 2f, k * 0.6f, hot, CiRed, CiOrange, 3);
            NodeGrid(cx, cy, hot);
        }

        /// <summary>289 雷柱：中央粗天柱自地贯上，两侧细电傍柱。</summary>
        private void PaintPillar(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            BoltGrid(cx, cy - 19f, cx, cy + 3f, k, hot, CiVerm, CiWhite, 7);
            BoltGrid(cx - 2f, cy - 17f, cx - 2f, cy + 2f, k * 0.55f, hot, CiRed, CiOrange, 5);
            BoltGrid(cx + 2f, cy - 17f, cx + 2f, cy + 2f, k * 0.55f, hot, CiRed, CiOrange, 5);
            for (int i = 0; i < 3; i++)
            {
                float y = cy - 14f + i * 7f;
                NodeGrid(cx, y, hot);
            }
        }

        /// <summary>290 万雷朝宗：中央雷核，六道短弧自盘内四外向心归朝。</summary>
        private void PaintLordRays(float k, bool hot)
        {
            float cx = GridCx, cy = GridCy;
            for (int i = 0; i < 6; i++)
            {
                float a = i * (float)Math.PI / 3f - (float)Math.PI / 6f;
                float rx = cx + (float)Math.Cos(a) * 15f;
                float ry = cy + (float)Math.Sin(a) * 9f;
                BoltGrid(rx, ry, cx + (float)Math.Cos(a) * 5f, cy + (float)Math.Sin(a) * 3f,
                    k * 0.85f, hot, CiVerm, CiLyel, 4);
            }
            NodeGrid(cx, cy, hot, true);
            NodeGrid(cx - 3f, cy - 1f, hot);
            NodeGrid(cx + 3f, cy - 1f, hot);
        }
    }
}
