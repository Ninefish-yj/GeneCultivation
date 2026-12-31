using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Diagnostics;
using Code.Combat.Fx.BigFx;
using Code.Combat.Fx.PixelFx;
using Code.Combat.TerrainRewrite;

namespace PxfxRender
{
    /// <summary>
    /// 整屏演出能力层离线渲染：trail（跨格轨迹链）/ wave（整屏浪弧）/ terrain（地形改写仿真）/
    /// chain（目标连锁逐跳接通）/ scorch（纯火：Circle 焦土改写 + 还原）/ waterland（纯水：Arc 水面改写 水→陆）。
    /// 纯逻辑离线烘帧，不开 Unity / WorldBox；与实机共用 BigFx 纯核心口径与 PixelFx 合成管线。
    /// 背景可由外部 --bg P6 PPM 底图（原版地块平铺）读入；未传时回退程序化底色。
    /// </summary>
    public static class BigFxRunner
    {
        private const int TileW = TiledFxGeometry.TileW;
        private const int TileH = TiledFxGeometry.TileH;

        public static int Run(string mode, string outDir, int fps, float duration, int seed, string bgPath)
        {
            Directory.CreateDirectory(outDir);
            switch (mode)
            {
                case "trail": return RunTrail(outDir, fps, duration, seed, bgPath);
                case "wave": return RunWave(outDir, fps, duration, seed, bgPath);
                case "terrain": return RunTerrain(outDir, fps, duration, seed);
                case "chain": return RunChain(outDir, fps, duration, seed, bgPath);
                case "scorch": return RunScorchFire(outDir, fps, duration);
                case "waterland": return RunWaterToLand(outDir, fps, duration);
                default:
                    Console.Error.WriteLine("unknown --mode: " + mode);
                    return 2;
            }
        }

        // ---- 跨格轨迹链 ----

        private static int RunTrail(string outDir, int fps, float duration, int seed, string bgPath)
        {
            if (fps <= 0) fps = 15;
            if (duration <= 0f) duration = 4.2f;
            var req = TrailRequest.FromTileOffsets(
                new[] { 0f, 8f, 17f, 28f }, new[] { 0f, -2f, 1f, -1f },
                BigFxElement.Thunder, duration, seed <= 0 ? 7 : seed);
            TrailPlan plan = TrailPlan.Build(req);
            if (plan == null)
            {
                Console.Error.WriteLine("trail plan 构造失败");
                return 3;
            }

            int cols = plan.Cols, rows = plan.Rows;
            int W = cols * TileW, H = rows * TileH;
            byte[] backdrop = TryLoadPpm(bgPath, W, H) ?? MakeBackdrop(W, H, true);
            byte[] dst = new byte[W * H * 4];
            var frame = new PxFrame(TileW, TileH);
            var painter = new PxPainter(frame);
            var baseRgba = new byte[TileW * TileH * 4];
            byte[] lightRgba = null;

            int frames = (int)Math.Round(duration * fps);
            for (int i = 0; i < frames; i++)
            {
                float t = Math.Max(0f, i / (float)fps - 0.3f); // 前 0.3s 留空，给出无内容起势帧
                Array.Copy(backdrop, dst, backdrop.Length);
                for (int c = 0; c < cols; c++)
                {
                    for (int r = 0; r < rows; r++)
                    {
                        frame.Clear();
                        painter.Reset();
                        PxLongTrailPainter.PaintTile(painter, plan, c, r, t);
                        PxRenderPipeline.SplitLayers(frame, baseRgba, ref lightRgba);
                        CompositeTile(dst, W, cols, rows, c, r, baseRgba, lightRgba);
                    }
                }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), W, H, dst);
            }
            Console.WriteLine("rendered(trail) " + frames + " frames " + W + "x" + H + " -> " + outDir);
            return 0;
        }

        // ---- 目标连锁（逐跳接通） ----

        private static int RunChain(string outDir, int fps, float duration, int seed, string bgPath)
        {
            if (fps <= 0) fps = 14;
            if (duration <= 0f) duration = 4.5f;
            // 节点 0 = 施法者起点；节点 1..4 = 四个目标。tileY 世界方向（向上为正），内部按世界格换算画布 y 向下。
            float[] tileX = { 0f, 9f, 16f, 24f, 31f };
            float[] tileY = { 0f, 2f, -2f, 1f, 0f };
            var req = TrailRequest.FromActorChain(tileX, tileY, BigFxElement.Thunder,
                duration, seed <= 0 ? 284 : seed);
            TrailPlan plan = TrailPlan.Build(req);
            if (plan == null)
            {
                Console.Error.WriteLine("chain plan 构造失败");
                return 3;
            }

            int cols = plan.Cols, rows = plan.Rows;
            int W = cols * TileW, H = rows * TileH;
            byte[] backdrop = TryLoadPpm(bgPath, W, H) ?? MakeBackdrop(W, H, true);
            byte[] dst = new byte[W * H * 4];
            var frame = new PxFrame(TileW, TileH);
            var painter = new PxPainter(frame);
            var baseRgba = new byte[TileW * TileH * 4];
            byte[] lightRgba = null;

            int frames = (int)Math.Round(plan.DurationSeconds * fps);
            for (int i = 0; i < frames; i++)
            {
                float t = i / (float)fps;
                Array.Copy(backdrop, dst, backdrop.Length);
                for (int c = 0; c < cols; c++)
                {
                    for (int r = 0; r < rows; r++)
                    {
                        frame.Clear();
                        painter.Reset();
                        PxLongTrailPainter.PaintTile(painter, plan, c, r, t);
                        PxRenderPipeline.SplitLayers(frame, baseRgba, ref lightRgba);
                        CompositeTile(dst, W, cols, rows, c, r, baseRgba, lightRgba);
                    }
                }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), W, H, dst);
            }

            // stats：节点坐标（画布 px，相对瓦片网格原点）、各跳起点秒与点亮帧号、线段长度。
            int segs = plan.NodeCount - 1;
            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("  \"note\": " + JsonStr("纯逻辑离线连锁烘帧，不含 WorldBox 贴图重绘耗时") + ",\n");
            sb.Append("  \"mode\": \"chain\",\n");
            sb.Append("  \"nodeCount\": " + plan.NodeCount + ",\n");
            sb.Append("  \"chained\": " + (plan.Chained ? "true" : "false") + ",\n");
            sb.Append("  \"element\": " + JsonStr(plan.Element.ToString()) + ",\n");
            sb.Append("  \"seed\": " + plan.Seed + ",\n");
            sb.Append("  \"lengthTiles\": " + plan.LengthTiles.ToString("0.00", CultureInfo.InvariantCulture) + ",\n");
            sb.Append("  \"lengthPx\": " + plan.LengthPx.ToString("0.00", CultureInfo.InvariantCulture) + ",\n");
            sb.Append("  \"cols\": " + cols + ", \"rows\": " + rows + ",\n");
            sb.Append("  \"widthPx\": " + W + ", \"heightPx\": " + H + ",\n");
            sb.Append("  \"durationSeconds\": " + plan.DurationSeconds.ToString("0.00", CultureInfo.InvariantCulture) + ",\n");
            sb.Append("  \"fps\": " + fps + ",\n");
            sb.Append("  \"frames\": " + frames + ",\n");
            sb.Append("  \"segmentStartSeconds\": [");
            for (int k = 0; k < segs; k++)
                sb.Append((k > 0 ? ", " : "") + plan.SegmentStartSeconds[k].ToString("0.000", CultureInfo.InvariantCulture));
            sb.Append("],\n");
            sb.Append("  \"segmentLengthsPx\": [");
            for (int k = 0; k < segs; k++)
                sb.Append((k > 0 ? ", " : "") + plan.SegmentLengthsPx[k].ToString("0.00", CultureInfo.InvariantCulture));
            sb.Append("],\n");
            sb.Append("  \"segmentLitFrame\": [");
            for (int k = 0; k < segs; k++)
            {
                int f = (int)Math.Round(plan.SegmentStartSeconds[k] * fps);
                if (k > 0) sb.Append(", ");
                sb.Append(f.ToString(CultureInfo.InvariantCulture));
            }
            sb.Append("],\n");
            sb.Append("  \"nodeTileX\": [");
            for (int k = 0; k < plan.NodeCount; k++)
                sb.Append((k > 0 ? ", " : "") + tileX[k].ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append("],\n");
            sb.Append("  \"nodeTileY\": [");
            for (int k = 0; k < plan.NodeCount; k++)
                sb.Append((k > 0 ? ", " : "") + tileY[k].ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append("],\n");
            sb.Append("  \"nodeCanvasPx\": [");
            for (int k = 0; k < plan.NodeCount; k++)
            {
                float nx = plan.NodeX[k] - plan.GridLeft;
                float ny = plan.NodeY[k] - plan.GridTop;
                if (k > 0) sb.Append(", ");
                sb.Append("[ " + nx.ToString("0.00", CultureInfo.InvariantCulture) + ", "
                    + ny.ToString("0.00", CultureInfo.InvariantCulture) + " ]");
            }
            sb.Append("]\n}\n");
            File.WriteAllText(Path.Combine(outDir, "stats.json"), sb.ToString());

            Console.WriteLine("rendered(chain) " + frames + " frames " + W + "x" + H + " -> " + outDir);
            Console.WriteLine("[chain-stats] 节点=" + plan.NodeCount
                + " 跨格=" + plan.LengthTiles.ToString("0.0", CultureInfo.InvariantCulture)
                + " 瓦片=" + cols + "x" + rows
                + " 各跳起点=" + string.Join("/", plan.SegmentStartSeconds));
            return 0;
        }

        // ---- 整屏浪弧 ----

        private static int RunWave(string outDir, int fps, float duration, int seed, string bgPath)
        {
            if (fps <= 0) fps = 15;
            if (duration <= 0f) duration = 3.4f;
            var spec = WaveArcSpec.Default(BigFxElement.Water, duration, seed <= 0 ? 3 : seed);
            int cols = WaveArcSpec.Cols, rows = WaveArcSpec.Rows;
            int W = (int)WaveArcSpec.WidthPx, H = (int)WaveArcSpec.HeightPx;
            byte[] backdrop = TryLoadPpm(bgPath, W, H) ?? MakeBackdrop(W, H, true);
            byte[] dst = new byte[W * H * 4];
            var frame = new PxFrame(TileW, TileH);
            var painter = new PxPainter(frame);
            var baseRgba = new byte[TileW * TileH * 4];
            byte[] lightRgba = null;

            int frames = (int)Math.Round(spec.DurationSeconds * fps);
            for (int i = 0; i < frames; i++)
            {
                float t = i / (float)fps;
                Array.Copy(backdrop, dst, backdrop.Length);
                for (int c = 0; c < cols; c++)
                {
                    for (int r = 0; r < rows; r++)
                    {
                        frame.Clear();
                        painter.Reset();
                        PxWaveArcPainter.PaintTile(painter, spec.Element, t, spec.DurationSeconds, spec.Seed, c, r);
                        PxRenderPipeline.SplitLayers(frame, baseRgba, ref lightRgba);
                        CompositeTile(dst, W, cols, rows, c, r, baseRgba, lightRgba);
                    }
                }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), W, H, dst);
            }
            Console.WriteLine("rendered(wave) " + frames + " frames " + W + "x" + H + " -> " + outDir);
            return 0;
        }

        // ---- 地形改写仿真（只导出状态文本 + stats；贴图拼板由预览脚本按 state 完成） ----

        private static int RunTerrain(string outDir, int fps, float duration, int seed)
        {
            if (fps <= 0) fps = 12;
            if (duration <= 0f) duration = 6.0f;
            const int mapW = 40, mapH = 32, pxPerCell = 16;

            var sim = new TerrainGridSim(mapW, mapH, true);
            var initial = new TerrainCellState[mapW * mapH];
            for (int y = 0; y < mapH; y++)
                for (int x = 0; x < mapW; x++)
                    initial[y * mapW + x] = sim.Get(x, y);

            // 阶段1：焦土 Circle（可还原）；阶段2：浪弧冲刷 Arc（持久留存）。
            var firePlan = TerrainRewriteCore.PlanCircle(12f, 10f,
                TerrainRewriteCore.ScorchCircleRadiusTiles, TerrainRewriteKind.Scorch, mapW, mapH);
            var arcPlan = TerrainRewriteCore.PlanArc(34f, 16f,
                TerrainRewriteCore.WaveArcRadiusTiles, 180f,
                TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.LandToWater, mapW, mapH);
            var opFire = sim.BeginOp(firePlan, 2.5f, false);
            var opArc = sim.BeginOp(arcPlan, 0f, true);

            const int perFrame = 96;
            var swApply = Stopwatch.StartNew();
            var swRestore = Stopwatch.StartNew();
            double applyMs = 0, restoreMs = 0;
            int arcApplyStartFrame = (int)Math.Round(1.2f * fps);

            int frames = (int)Math.Round(duration * fps);

            for (int i = 0; i < frames; i++)
            {
                float age = i / (float)fps;
                opFire.Age = age;
                opArc.Age = age;

                // 阶段1：焦土逐帧切片烧地（前 0.3s 留空，给出改写前的干净首帧）。
                if (age >= 0.3f && !opFire.AppliedDone)
                {
                    swApply.Restart();
                    sim.ApplySlice(opFire, perFrame);
                    swApply.Stop();
                    applyMs += swApply.Elapsed.TotalMilliseconds;
                }
                // 阶段2：浪弧逐帧切片冲刷（持久，不还原）。
                if (i >= arcApplyStartFrame && !opArc.AppliedDone)
                {
                    swApply.Restart();
                    sim.ApplySlice(opArc, perFrame);
                    swApply.Stop();
                    applyMs += swApply.Elapsed.TotalMilliseconds;
                }
                // 到点后逐帧还原焦土圈。
                if (TerrainRewriteCore.ShouldRestore(age, opFire.RestoreAfterSeconds, opFire.Persist)
                    && !opFire.RestoreDone)
                {
                    swRestore.Restart();
                    sim.RestoreSlice(opFire, perFrame);
                    swRestore.Stop();
                    restoreMs += swRestore.Elapsed.TotalMilliseconds;
                }

                WriteStateFrame(outDir, i, sim, mapW, mapH);
            }

            // 还原校验：焦土快照格是否逐格回到初始状态；以及全图与初始快照的差异格数（弧为持久留存）。
            bool fireRestoreMatchesInitial = true;
            foreach (var s in opFire.RestoreQueue)
            {
                if (sim.Get(s.X, s.Y) != s.State) { fireRestoreMatchesInitial = false; break; }
            }
            int diffFromInitial = 0;
            for (int y = 0; y < mapH; y++)
                for (int x = 0; x < mapW; x++)
                    if (sim.Get(x, y) != initial[y * mapW + x]) diffFromInitial++;

            var stats = new StringBuilder();
            stats.Append("{\n");
            stats.Append("  \"note\": \"纯逻辑仿真，不含 WorldBox 贴图重绘耗时\",\n");
            stats.Append("  \"mapW\": " + mapW + ", \"mapH\": " + mapH + ", \"pixelsPerCell\": " + pxPerCell + ",\n");
            stats.Append("  \"perFrameSlices\": " + perFrame + ",\n");
            stats.Append("  \"fireAppliedCount\": " + opFire.AppliedCount + ",\n");
            stats.Append("  \"fireRestoredCount\": " + opFire.RestoredCount + ",\n");
            stats.Append("  \"arcAppliedCount\": " + opArc.AppliedCount + ",\n");
            stats.Append("  \"applySliceTotalMs\": " + applyMs.ToString("0.000", CultureInfo.InvariantCulture) + ",\n");
            stats.Append("  \"restoreSliceTotalMs\": " + restoreMs.ToString("0.000", CultureInfo.InvariantCulture) + ",\n");
            stats.Append("  \"fireRestoreMatchesInitial\": " + (fireRestoreMatchesInitial ? "true" : "false") + ",\n");
            stats.Append("  \"diffFromInitialAfterAll\": " + diffFromInitial + ",\n");
            stats.Append("  \"frames\": " + frames + ", \"fps\": " + fps + ", \"durationSeconds\": "
                + duration.ToString("0.00", CultureInfo.InvariantCulture) + "\n");
            stats.Append("}\n");
            File.WriteAllText(Path.Combine(outDir, "stats.json"), stats.ToString());

            Console.WriteLine("rendered(terrain) " + frames + " frames " + mapW * pxPerCell + "x" + mapH * pxPerCell + " -> " + outDir);
            Console.WriteLine("[terrain-stats] 被改格(焦土)=" + opFire.AppliedCount
                + " 还原格=" + opFire.RestoredCount
                + " 弧冲刷格=" + opArc.AppliedCount
                + " 切片/帧=" + perFrame
                + " ApplySlice=" + applyMs.ToString("0.000", CultureInfo.InvariantCulture) + "ms"
                + " RestoreSlice=" + restoreMs.ToString("0.000", CultureInfo.InvariantCulture) + "ms"
                + " 还原逐格一致=" + fireRestoreMatchesInitial
                + " 全图差异格=" + diffFromInitial
                + "（纯逻辑仿真，不含 WorldBox 贴图重绘耗时）");
            return 0;
        }

        // ---- 纯火：Circle 焦土改写 + 还原（全陆地，全程无水域；不铺浪弧冲刷） ----

        private static int RunScorchFire(string outDir, int fps, float duration)
        {
            if (fps <= 0) fps = 12;
            if (duration <= 0f) duration = 12.0f;
            const int mapW = 40, mapH = 32, pxPerCell = 16;

            // demoMap=false：初始即全陆地，state 文本里不出现任何水域格。
            var sim = new TerrainGridSim(mapW, mapH, false);
            var initial = new TerrainCellState[mapW * mapH];
            for (int y = 0; y < mapH; y++)
                for (int x = 0; x < mapW; x++)
                    initial[y * mapW + x] = sim.Get(x, y);

            var firePlan = TerrainRewriteCore.PlanCircle(20f, 16f,
                TerrainRewriteCore.ScorchCircleRadiusTiles, TerrainRewriteKind.Scorch, mapW, mapH);
            var opFire = sim.BeginOp(firePlan, 10f, false);

            const int perFrame = 96;
            var swApply = Stopwatch.StartNew();
            var swRestore = Stopwatch.StartNew();
            double applyMs = 0, restoreMs = 0;

            int frames = (int)Math.Round(duration * fps);
            for (int i = 0; i < frames; i++)
            {
                float age = i / (float)fps;
                opFire.Age = age;
                if (age >= 0.3f && !opFire.AppliedDone)
                {
                    swApply.Restart();
                    sim.ApplySlice(opFire, perFrame);
                    swApply.Stop();
                    applyMs += swApply.Elapsed.TotalMilliseconds;
                }
                if (TerrainRewriteCore.ShouldRestore(age, opFire.RestoreAfterSeconds, opFire.Persist)
                    && !opFire.RestoreDone)
                {
                    swRestore.Restart();
                    sim.RestoreSlice(opFire, perFrame);
                    swRestore.Stop();
                    restoreMs += swRestore.Elapsed.TotalMilliseconds;
                }
                WriteStateFrame(outDir, i, sim, mapW, mapH);
            }

            bool fireRestoreMatchesInitial = true;
            foreach (var s in opFire.RestoreQueue)
            {
                if (sim.Get(s.X, s.Y) != s.State) { fireRestoreMatchesInitial = false; break; }
            }
            int waterCells = sim.CountOf(TerrainCellState.Water);
            int scorchCellsFinal = sim.CountOf(TerrainCellState.Scorched);
            int diffFromInitial = sim.DiffFromInitial();

            var stats = new StringBuilder();
            stats.Append("{\n");
            stats.Append("  \"note\": " + JsonStr("纯逻辑仿真，不含 WorldBox 贴图重绘耗时；纯火焦土，全程无水域") + ",\n");
            stats.Append("  \"mapW\": " + mapW + ", \"mapH\": " + mapH + ", \"pixelsPerCell\": " + pxPerCell + ",\n");
            stats.Append("  \"perFrameSlices\": " + perFrame + ",\n");
            stats.Append("  \"fireAppliedCount\": " + opFire.AppliedCount + ",\n");
            stats.Append("  \"fireRestoredCount\": " + opFire.RestoredCount + ",\n");
            stats.Append("  \"applySliceTotalMs\": " + applyMs.ToString("0.000", CultureInfo.InvariantCulture) + ",\n");
            stats.Append("  \"restoreSliceTotalMs\": " + restoreMs.ToString("0.000", CultureInfo.InvariantCulture) + ",\n");
            stats.Append("  \"fireRestoreMatchesInitial\": " + (fireRestoreMatchesInitial ? "true" : "false") + ",\n");
            stats.Append("  \"waterCellCount\": " + waterCells + ",\n");
            stats.Append("  \"scorchCellCountAfterAll\": " + scorchCellsFinal + ",\n");
            stats.Append("  \"diffFromInitialAfterAll\": " + diffFromInitial + ",\n");
            stats.Append("  \"frames\": " + frames + ", \"fps\": " + fps + ", \"durationSeconds\": "
                + duration.ToString("0.00", CultureInfo.InvariantCulture) + "\n");
            stats.Append("}\n");
            File.WriteAllText(Path.Combine(outDir, "stats.json"), stats.ToString());

            Console.WriteLine("rendered(scorch) " + frames + " frames " + mapW * pxPerCell + "x" + mapH * pxPerCell + " -> " + outDir);
            Console.WriteLine("[scorch-stats] 焦土改写格=" + opFire.AppliedCount
                + " 还原格=" + opFire.RestoredCount
                + " ApplySlice=" + applyMs.ToString("0.000", CultureInfo.InvariantCulture) + "ms"
                + " RestoreSlice=" + restoreMs.ToString("0.000", CultureInfo.InvariantCulture) + "ms"
                + " 还原逐格一致=" + fireRestoreMatchesInitial
                + " 水域格=" + waterCells);
            return 0;
        }

        // ---- 纯水：Arc 水面改写 水→陆（持久留存；全程无焦土/火焰色） ----

        private static int RunWaterToLand(string outDir, int fps, float duration)
        {
            if (fps <= 0) fps = 12;
            if (duration <= 0f) duration = 4.0f;
            const int mapW = 40, mapH = 32, pxPerCell = 16;

            // 水面为主：初始即大片水面，顶部/底边留岸边陆带，零散小岛；Arc 只落水面，陆地一格不碰。
            var sim = new TerrainGridSim(mapW, mapH, false);
            var rng = new Random(3);
            for (int y = 0; y < mapH; y++)
            {
                for (int x = 0; x < mapW; x++)
                {
                    bool shore = y <= 1 || y >= mapH - 2;
                    bool island = rng.NextDouble() < 0.05;
                    sim.Set(x, y, (shore || island) ? TerrainCellState.Land : TerrainCellState.Water);
                }
            }
            var initial = new TerrainCellState[mapW * mapH];
            for (int y = 0; y < mapH; y++)
                for (int x = 0; x < mapW; x++)
                    initial[y * mapW + x] = sim.Get(x, y);

            // 弧带从地图中段朝左扫过（180°），内径 0.55R..R；只落水面/洼地，陆地一格不碰。
            var arcPlan = TerrainRewriteCore.PlanArc(20f, 15f,
                TerrainRewriteCore.WaveArcRadiusTiles, 180f,
                TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.WaterToLand, mapW, mapH);
            var opArc = sim.BeginOp(arcPlan, 0f, true);

            const int perFrame = 96;
            var swApply = Stopwatch.StartNew();
            double applyMs = 0;

            int frames = (int)Math.Round(duration * fps);
            for (int i = 0; i < frames; i++)
            {
                float age = i / (float)fps;
                opArc.Age = age;
                if (age >= 0.3f && !opArc.AppliedDone)
                {
                    swApply.Restart();
                    sim.ApplySlice(opArc, perFrame);
                    swApply.Stop();
                    applyMs += swApply.Elapsed.TotalMilliseconds;
                }
                WriteStateFrame(outDir, i, sim, mapW, mapH);
            }

            // 校验：被改格全部来自初始水面/洼地；图中不出现任何焦土格。
            bool allAppliedWereWater = true;
            foreach (var s in opArc.Saved)
            {
                var st = initial[s.Y * mapW + s.X];
                if (st != TerrainCellState.Water && st != TerrainCellState.Pit) { allAppliedWereWater = false; break; }
            }
            int waterInitial = 0, waterFinal = 0;
            for (int y = 0; y < mapH; y++)
                for (int x = 0; x < mapW; x++)
                {
                    if (initial[y * mapW + x] == TerrainCellState.Water) waterInitial++;
                    if (sim.Get(x, y) == TerrainCellState.Water) waterFinal++;
                }
            int scorchCells = sim.CountOf(TerrainCellState.Scorched);

            var stats = new StringBuilder();
            stats.Append("{\n");
            stats.Append("  \"note\": " + JsonStr("纯逻辑仿真，不含 WorldBox 贴图重绘耗时；纯水水面改写 水→陆，全程无焦土") + ",\n");
            stats.Append("  \"mapW\": " + mapW + ", \"mapH\": " + mapH + ", \"pixelsPerCell\": " + pxPerCell + ",\n");
            stats.Append("  \"perFrameSlices\": " + perFrame + ",\n");
            stats.Append("  \"waterToLandAppliedCount\": " + opArc.AppliedCount + ",\n");
            stats.Append("  \"allAppliedWereWaterOrPit\": " + (allAppliedWereWater ? "true" : "false") + ",\n");
            stats.Append("  \"waterCellCountInitial\": " + waterInitial + ",\n");
            stats.Append("  \"waterCellCountFinal\": " + waterFinal + ",\n");
            stats.Append("  \"scorchCellCount\": " + scorchCells + ",\n");
            stats.Append("  \"applySliceTotalMs\": " + applyMs.ToString("0.000", CultureInfo.InvariantCulture) + ",\n");
            stats.Append("  \"frames\": " + frames + ", \"fps\": " + fps + ", \"durationSeconds\": "
                + duration.ToString("0.00", CultureInfo.InvariantCulture) + "\n");
            stats.Append("}\n");
            File.WriteAllText(Path.Combine(outDir, "stats.json"), stats.ToString());

            Console.WriteLine("rendered(waterland) " + frames + " frames " + mapW * pxPerCell + "x" + mapH * pxPerCell + " -> " + outDir);
            Console.WriteLine("[waterland-stats] 水面改写(水→陆)格=" + opArc.AppliedCount
                + " 全为初始水面/洼地=" + allAppliedWereWater
                + " 焦土格=" + scorchCells
                + " 初始水面=" + waterInitial + " 终态水面=" + waterFinal);
            return 0;
        }

        private static char StateChar(TerrainCellState st)
        {
            switch (st)
            {
                case TerrainCellState.Water: return 'W';
                case TerrainCellState.Pit: return 'P';
                case TerrainCellState.Scorched: return 'S';
                case TerrainCellState.Lava: return 'V';
                case TerrainCellState.Rift: return 'R';
                default: return 'L';
            }
        }

        private static void WriteStateFrame(string outDir, int index, TerrainGridSim sim, int mapW, int mapH)
        {
            var sb = new StringBuilder(mapW * (mapH + 1));
            for (int y = 0; y < mapH; y++)
            {
                for (int x = 0; x < mapW; x++)
                    sb.Append(StateChar(sim.Get(x, y)));
                sb.Append('\n');
            }
            File.WriteAllText(Path.Combine(outDir,
                "f" + index.ToString("D4", CultureInfo.InvariantCulture) + ".txt"), sb.ToString());
        }

        // ---- 合成 / 背景 / 输出 ----

        private static void CompositeTile(byte[] dst, int dstW, int cols, int rows, int c, int r,
            byte[] baseRgba, byte[] lightRgba)
        {
            int ox = c * TileW, oy = r * TileH;
            for (int ty = 0; ty < TileH; ty++)
            {
                int dy = oy + ty;
                if (dy >= dst.Length / 4 / dstW) continue;
                for (int tx = 0; tx < TileW; tx++)
                {
                    int dx = ox + tx;
                    int di = (dy * dstW + dx) * 4;
                    int si = (ty * TileW + tx) * 4;
                    byte la = 0, lr = 0, lg = 0, lb = 0;
                    if (lightRgba != null && lightRgba[si + 3] != 0)
                    {
                        la = lightRgba[si + 3];
                        lr = lightRgba[si]; lg = lightRgba[si + 1]; lb = lightRgba[si + 2];
                    }
                    PxRenderPipeline.BlendPixel(dst, di,
                        baseRgba[si], baseRgba[si + 1], baseRgba[si + 2], baseRgba[si + 3],
                        lr, lg, lb, la);
                }
            }
        }

        /// <summary>读取 P6 PPM 底图；尺寸不符或缺失时返回 null（调用方回退程序化底色）。</summary>
        private static byte[] TryLoadPpm(string path, int w, int h)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try
            {
                byte[] all = File.ReadAllBytes(path);
                int pos = 0;
                string magic = ReadPpmToken(all, ref pos);
                if (magic != "P6") return null;
                int pw = int.Parse(ReadPpmToken(all, ref pos), CultureInfo.InvariantCulture);
                int ph = int.Parse(ReadPpmToken(all, ref pos), CultureInfo.InvariantCulture);
                int maxv = int.Parse(ReadPpmToken(all, ref pos), CultureInfo.InvariantCulture);
                if (pw != w || ph != h || maxv != 255) return null;
                // P6：maxv 之后恰好一个空白字节（换行）即进入二进制像素流；ReadPpmToken 停在分隔符上，须跳过。
                int data = pos;
                if (data < all.Length && (all[data] == '\n' || all[data] == '\r' || all[data] == ' ' || all[data] == '\t'))
                    data++;
                if (data + w * h * 3 > all.Length) return null;
                var rgba = new byte[w * h * 4];
                for (int i = 0; i < w * h; i++)
                {
                    rgba[i * 4] = all[data + i * 3];
                    rgba[i * 4 + 1] = all[data + i * 3 + 1];
                    rgba[i * 4 + 2] = all[data + i * 3 + 2];
                    rgba[i * 4 + 3] = 255;
                }
                return rgba;
            }
            catch { return null; }
        }

        private static string ReadPpmToken(byte[] all, ref int pos)
        {
            int n = all.Length;
            while (pos < n)
            {
                byte b = all[pos];
                if (b == '#') { while (pos < n && all[pos] != '\n') pos++; continue; }
                if (b == ' ' || b == '\t' || b == '\r' || b == '\n') { pos++; continue; }
                break;
            }
            int start = pos;
            while (pos < n)
            {
                byte b = all[pos];
                if (b == ' ' || b == '\t' || b == '\r' || b == '\n' || b == '#') break;
                pos++;
            }
            return Encoding.ASCII.GetString(all, start, pos - start);
        }

        private static byte[] MakeBackdrop(int w, int h, bool waterBand)
        {
            var buf = new byte[w * h * 4];
            uint land = PxColor.Hex("#333c2a");
            uint water = PxColor.Hex("#24507a");
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isWater = waterBand && y > h * 0.55f && y < h * 0.72f;
                    uint c = isWater ? water : land;
                    int i = (y * w + x) * 4;
                    buf[i] = (byte)PxColor.Red(c);
                    buf[i + 1] = (byte)PxColor.Green(c);
                    buf[i + 2] = (byte)PxColor.Blue(c);
                    buf[i + 3] = 255;
                }
            }
            return buf;
        }

        private static string JsonStr(string pText)
        {
            var sb = new StringBuilder("\"");
            foreach (char c in pText)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(c); break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        private static void WritePpm(string path, int w, int h, byte[] rgba)
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                var head = Encoding.ASCII.GetBytes("P6\n" + w + " " + h + "\n255\n");
                fs.Write(head, 0, head.Length);
                var rgb = new byte[w * h * 3];
                for (int i = 0, j = 0; i < rgba.Length; i += 4, j += 3)
                {
                    rgb[j] = rgba[i];
                    rgb[j + 1] = rgba[i + 1];
                    rgb[j + 2] = rgba[i + 2];
                }
                fs.Write(rgb, 0, rgb.Length);
            }
        }
    }
}
