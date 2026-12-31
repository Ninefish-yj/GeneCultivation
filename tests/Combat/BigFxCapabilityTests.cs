#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Combat.Fx.BigFx;
using Code.Combat.TerrainRewrite;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 整屏演出能力层（长时跨格轨迹 / 整屏浪弧 / 地形改写带还原）纯逻辑单测：
    ///   - 轨迹：两点直线与 3–5 节点折线、跨 16–30 格、3–8 秒、渐衰包络、瓦片网格覆盖全部路径点；
    ///   - 浪弧：画幅 600–900px、时长 2–5 秒、弧头前推位移、弧头前缘无波、白沫/波体上下关系；
    ///   - 地形改写：水↔陆/水→洼地/焦土/岩浆/裂谷的规则表、Circle 半径 12 格、Arc 跨 24–30 格、
    ///     分帧切片预算、到点按快照还原（与初始网格逐格一致）、持久留存不还原、还原幂等。
    /// </summary>
    public class BigFxCapabilityTests
    {
        // ---------- 能力 1：长时跨格轨迹 ----------

        [Fact]
        public void Trail_TwoPointStraight_Covers20Tiles_InSpec()
        {
            var req = TrailRequest.FromTileOffsets(new[] { 0f, 20f }, new[] { 0f, 0f }, BigFxElement.Thunder, 4f, 7);
            var plan = TrailPlan.Build(req);
            Assert.NotNull(plan);
            Assert.Equal(2, plan.NodeCount);
            Assert.InRange(plan.LengthTiles, 16f, 30f);
            Assert.InRange(plan.LengthTiles, 19.5f, 20.5f);
            Assert.Equal(4f, plan.DurationSeconds, 3);
            Assert.True(plan.WithinSpec);
            Assert.True(plan.Cols >= 3 && plan.Cols <= TiledFxGeometry.MaxTileColumns);
            Assert.True(plan.Cols * plan.Rows <= TiledFxGeometry.MaxTileCount);
        }

        [Fact]
        public void Trail_Polyline_3To5Nodes_SpansTargetRange()
        {
            float[] tx = { 0f, 8f, 17f, 28f };
            float[] ty = { 0f, -2f, 1f, -1f };
            var plan = TrailPlan.Build(TrailRequest.FromTileOffsets(tx, ty, BigFxElement.Thunder, 4f, 3));
            Assert.NotNull(plan);
            Assert.Equal(4, plan.NodeCount);
            Assert.InRange(plan.LengthTiles, 20f, 30f);
            Assert.True(plan.WithinSpec);

            // 超过 5 节点截到 5 个（规格上限），不抛异常
            var overflow = TrailPlan.Build(TrailRequest.FromTileOffsets(
                new[] { 0f, 4f, 8f, 12f, 16f, 20f, 24f }, new float[7], BigFxElement.Fire, 4f, 1));
            Assert.Equal(5, overflow.NodeCount);
            // 1 个节点不够，返回 null（调用方回退）
            Assert.Null(TrailPlan.Build(TrailRequest.FromTileOffsets(new[] { 0f }, new[] { 0f }, BigFxElement.Water)));
        }

        [Fact]
        public void Trail_Duration_ClampedTo3To8Seconds()
        {
            var shortPlan = TrailPlan.Build(TrailRequest.FromTileOffsets(new[] { 0f, 20f }, new[] { 0f, 0f }, BigFxElement.Thunder, 1f));
            var longPlan = TrailPlan.Build(TrailRequest.FromTileOffsets(new[] { 0f, 20f }, new[] { 0f, 0f }, BigFxElement.Thunder, 20f));
            Assert.Equal(3f, shortPlan.DurationSeconds, 3);
            Assert.Equal(8f, longPlan.DurationSeconds, 3);
        }

        [Fact]
        public void Trail_Envelope_RisesFast_Holds_FadesToZero()
        {
            const float dur = 4f;
            Assert.Equal(0f, TrailPlan.Envelope(0f, dur), 4);
            Assert.Equal(0f, TrailPlan.Envelope(dur, dur), 4);
            Assert.Equal(0f, TrailPlan.Envelope(dur + 1f, dur), 4);
            float early = TrailPlan.Envelope(0.15f, dur);
            float hold = TrailPlan.Envelope(1.2f, dur);
            float midFade = TrailPlan.Envelope(2.6f, dur);
            float lateFade = TrailPlan.Envelope(3.4f, dur);
            Assert.True(early > 0.5f);
            Assert.Equal(1f, hold, 3);
            Assert.True(midFade > 0f && midFade < hold);
            Assert.True(lateFade < midFade);
            Assert.True(lateFade > 0f);
            // 渐衰段单调不增
            float prev = hold;
            for (float t = 1.7f; t < dur; t += 0.1f)
            {
                float e = TrailPlan.Envelope(t, dur);
                Assert.True(e <= prev + 1e-4f);
                prev = e;
            }
        }

        [Fact]
        public void Trail_Grid_FitsEveryPathPoint()
        {
            var plan = TrailPlan.Build(TrailRequest.FromTileOffsets(
                new[] { 0f, 8f, 17f, 28f }, new[] { 0f, -2f, 1f, -1f }, BigFxElement.Thunder, 4f, 5));
            float maxX = plan.Cols * TiledFxGeometry.TileW;
            float maxY = plan.Rows * TiledFxGeometry.TileH;
            for (int i = 0; i < plan.PathX.Length; i++)
            {
                float gx = plan.PathX[i] - plan.GridLeft;
                float gy = plan.PathY[i] - plan.GridTop;
                Assert.InRange(gx, 0f, maxX);
                Assert.InRange(gy, 0f, maxY);
            }
            // 节点电环半径随包络外扩
            Assert.True(TrailPlan.NodeRingRadiusPx(1.0f, 4f) > TrailPlan.NodeRingRadiusPx(3.9f, 4f));
            // 沿线脉冲在推进（不是静贴）
            Assert.True(TrailPlan.PulseArcPx(0.6f, plan.LengthPx) > TrailPlan.PulseArcPx(0.1f, plan.LengthPx));
        }

        // ---------- 能力 2：整屏级浪弧 ----------

        [Fact]
        public void WaveArc_Spec_StaysIn600To900Px_And2To5Seconds()
        {
            Assert.InRange(WaveArcSpec.WidthPx, 600f, 900f);
            Assert.Equal(WaveArcSpec.WidthPx, WaveArcSpec.Cols * TiledFxGeometry.TileW, 3);
            Assert.Equal(WaveArcSpec.HeightPx, WaveArcSpec.Rows * TiledFxGeometry.TileH, 3);
            Assert.InRange(WaveArcSpec.WidthTiles, 24f, 30f);
            Assert.True(WaveArcCore.WithinSpec(WaveArcSpec.DefaultDuration));
            Assert.Equal(WaveArcSpec.MinDuration, WaveArcCore.ClampDuration(0.4f), 3);
            Assert.Equal(WaveArcSpec.MaxDuration, WaveArcCore.ClampDuration(9f), 3);
            // 瓦片数在预算内（不建单张巨图）
            Assert.True(WaveArcSpec.Cols * WaveArcSpec.Rows <= TiledFxGeometry.MaxTileCount);
        }

        [Fact]
        public void WaveArc_Head_AdvancesForward_NotStatic()
        {
            const float dur = 3.2f;
            float startX = WaveArcCore.HeadX(0.01f, dur);
            float midX = WaveArcCore.HeadX(dur * 0.5f, dur);
            float endX = WaveArcCore.HeadX(dur * 0.999f, dur);
            Assert.True(midX > startX + 100f);
            Assert.True(endX > midX + 100f);
            float travel = endX - startX;
            Assert.True(travel >= 16f * TiledFxGeometry.PixelsPerTile);
            Assert.True(travel / TiledFxGeometry.PixelsPerTile >= 20f);
        }

        [Fact]
        public void WaveArc_Crest_AheadOfHeadIsEmpty_HeadBulgeAboveBaseline()
        {
            const float dur = 3.2f;
            float t = 1.2f;
            float headX = WaveArcCore.HeadX(t, dur);
            Assert.True(float.IsNaN(WaveArcCore.CrestY(headX + 40f, t, dur)));
            float atHead = WaveArcCore.CrestY(headX - 1f, t, dur);
            Assert.False(float.IsNaN(atHead));
            Assert.True(atHead < WaveArcSpec.CrestBaseY); // y 向下：更小 = 更高，弧头鼓包
            float behind = WaveArcCore.CrestY(headX - 120f, t, dur);
            Assert.False(float.IsNaN(behind));
            // 波体下缘在波峰下方（y 更大）
            float bottom = WaveArcCore.BodyBottomY(headX - 40f, t, dur);
            float crest = WaveArcCore.CrestY(headX - 40f, t, dur);
            Assert.True(bottom > crest + 20f);
            // 拖尾之外收尽
            float far = headX - 40f;
            Assert.True(WaveArcCore.CrestY(headX - WaveArcSpec.TrailLengthPx - 60f, t, dur) < float.MaxValue);
        }

        [Fact]
        public void WaveArc_Envelope_RisesAndFades()
        {
            const float dur = 3.2f;
            Assert.Equal(0f, WaveArcCore.Envelope(0f, dur), 4);
            Assert.Equal(0f, WaveArcCore.Envelope(dur, dur), 4);
            Assert.Equal(1f, WaveArcCore.Envelope(dur * 0.5f, dur), 3);
            Assert.True(WaveArcCore.Envelope(dur * 0.95f, dur) < 0.5f);
        }

        // ---------- 能力 3：改写水面/地形 ----------

        [Fact]
        public void TerrainRewrite_RuleTable_WaterAndLandTransitions()
        {
            Assert.Equal(TerrainCellState.Scorched, TerrainRewriteCore.NextState(TerrainRewriteKind.Scorch, TerrainCellState.Land));
            Assert.Equal(TerrainCellState.Water, TerrainRewriteCore.NextState(TerrainRewriteKind.Scorch, TerrainCellState.Water));
            Assert.Equal(TerrainCellState.Lava, TerrainRewriteCore.NextState(TerrainRewriteKind.Lava, TerrainCellState.Land));
            Assert.Equal(TerrainCellState.Rift, TerrainRewriteCore.NextState(TerrainRewriteKind.Rift, TerrainCellState.Land));

            // 水↔陆、水→洼地
            Assert.Equal(TerrainCellState.Land, TerrainRewriteCore.NextState(TerrainRewriteKind.WaterToLand, TerrainCellState.Water));
            Assert.Equal(TerrainCellState.Land, TerrainRewriteCore.NextState(TerrainRewriteKind.WaterToLand, TerrainCellState.Pit));
            Assert.Equal(TerrainCellState.Land, TerrainRewriteCore.NextState(TerrainRewriteKind.WaterToLand, TerrainCellState.Land));
            Assert.Equal(TerrainCellState.Water, TerrainRewriteCore.NextState(TerrainRewriteKind.LandToWater, TerrainCellState.Land));
            Assert.Equal(TerrainCellState.Pit, TerrainRewriteCore.NextState(TerrainRewriteKind.WaterToPit, TerrainCellState.Water));
            Assert.Equal(TerrainCellState.Lava, TerrainRewriteCore.NextState(TerrainRewriteKind.WaterToPit, TerrainCellState.Lava));

            Assert.False(TerrainRewriteCore.CanApply(TerrainRewriteKind.Scorch, TerrainCellState.Water));
            Assert.False(TerrainRewriteCore.CanApply(TerrainRewriteKind.WaterToPit, TerrainCellState.Land));
            Assert.True(TerrainRewriteCore.CanApply(TerrainRewriteKind.LandToWater, TerrainCellState.Land));
        }

        [Fact]
        public void TerrainRewrite_ScorchCircle_Radius12_CoversRadiusBand()
        {
            var plan = TerrainRewriteCore.PlanCircle(16f, 10f, TerrainRewriteCore.ScorchCircleRadiusTiles,
                TerrainRewriteKind.Scorch, 32, 20);
            Assert.Equal(RewriteShape.Circle, plan.Shape);
            Assert.InRange(plan.ExtentTiles, 22, 24); // 半径 12 格级：直径约 24 格（格心判定下 23 格）
            int expected = 0;
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 32; x++)
                {
                    float dx = x - 16f, dy = y - 10f;
                    if (dx * dx + dy * dy < 144f) expected++;
                }
            Assert.Equal(expected, plan.Count);
            Assert.InRange(plan.Count, 390, 430);
            // 由内向外排序（焦土圈中心先烧）
            for (int i = 1; i < plan.Count; i++)
                Assert.True(plan.Tiles[i].Dist + 1e-4f >= plan.Tiles[i - 1].Dist);
            Assert.Equal(0f, plan.Tiles[0].Sweep, 3);
        }

        [Fact]
        public void TerrainRewrite_WaveArcSweep_Spans24To30Tiles()
        {
            var plan = TerrainRewriteCore.PlanArc(8f, 16f, TerrainRewriteCore.WaveArcRadiusTiles, 0f,
                TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.LandToWater, 40, 32);
            Assert.Equal(RewriteShape.Arc, plan.Shape);
            Assert.True(plan.Count > 100);
            Assert.InRange(plan.ExtentTiles, 24, 30);
            Assert.InRange(plan.SpanYTiles, 24, 30);
            // 按扫掠方向（角度升序）排序：Sweep 单调不减
            for (int i = 1; i < plan.Count; i++)
                Assert.True(plan.Tiles[i].Sweep + 1e-4f >= plan.Tiles[i - 1].Sweep);
            // 所有目标都在弧带内且在朝向 ±55° 内
            for (int i = 0; i < plan.Count; i++)
            {
                RewriteTile t = plan.Tiles[i];
                float dx = t.X - 8f, dy = t.Y - 16f;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                Assert.InRange(dist, TerrainRewriteCore.WaveArcRadiusTiles * TerrainRewriteCore.WaveArcInnerRatio, TerrainRewriteCore.WaveArcRadiusTiles);
                float a = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                Assert.True(Math.Abs(TerrainRewriteCore.DeltaAngleDeg(a, 0f)) <= TerrainRewriteCore.WaveArcHalfAngleDeg + 0.01f);
            }
        }

        [Fact]
        public void TerrainRewrite_Slicing_RespectsPerFrameBudget()
        {
            var plan = TerrainRewriteCore.PlanCircle(16f, 10f, TerrainRewriteCore.ScorchCircleRadiusTiles,
                TerrainRewriteKind.Scorch, 32, 20);
            int cursor = 0;
            int frames = 0;
            int total = 0;
            int budget = TerrainRewriteCore.DefaultTilesPerFrame;
            while (cursor < plan.Count)
            {
                int n;
                int next = TerrainRewriteCore.NextSlice(cursor, plan.Count, budget, out n);
                Assert.True(n <= budget);
                total += n;
                cursor = next;
                frames++;
            }
            Assert.Equal(plan.Count, total);
            Assert.Equal(TerrainRewriteCore.ExpectedFrames(plan.Count, budget), frames);
            Assert.True(frames >= 4 && frames <= 6);
            // 预算夹紧
            Assert.Equal(TerrainRewriteCore.MinTilesPerFrame, TerrainRewriteCore.ClampPerFrame(1));
            Assert.Equal(TerrainRewriteCore.MaxTilesPerFrame, TerrainRewriteCore.ClampPerFrame(9999));
        }

        [Fact]
        public void TerrainRewrite_Sim_BurnThenRestore_MatchesInitialExactly()
        {
            var sim = new TerrainGridSim(32, 20, true);
            var plan = TerrainRewriteCore.PlanCircle(16f, 10f, TerrainRewriteCore.ScorchCircleRadiusTiles,
                TerrainRewriteKind.Scorch, 32, 20);
            var op = sim.BeginOp(plan, 2f, false);
            int budget = TerrainRewriteCore.DefaultTilesPerFrame;
            int frames = 0;
            while (!op.AppliedDone)
            {
                sim.ApplySlice(op, budget);
                op.Age += 0.25f;
                frames++;
                Assert.True(frames < 50);
            }
            Assert.True(op.AppliedCount > 0);
            Assert.True(sim.CountOf(TerrainCellState.Scorched) == op.AppliedCount);
            Assert.True(sim.DiffFromInitial() > 0);

            // 未到点不还原
            Assert.False(TerrainRewriteCore.ShouldRestore(1.5f, op.RestoreAfterSeconds, op.Persist));
            op.Age = 2.0f;
            Assert.True(TerrainRewriteCore.ShouldRestore(op.Age, op.RestoreAfterSeconds, op.Persist));
            int restoreFrames = 0;
            while (!op.RestoreDone)
            {
                sim.RestoreSlice(op, budget);
                restoreFrames++;
                Assert.True(restoreFrames < 50);
            }
            Assert.Equal(0, sim.DiffFromInitial());
            Assert.True(sim.MatchesInitial());
            Assert.Equal(0, sim.CountOf(TerrainCellState.Scorched));
            // 还原幂等
            Assert.Equal(0, sim.RestoreSlice(op, budget));
        }

        [Fact]
        public void TerrainRewrite_Sim_WaterOps_AndPersistNeverRestores()
        {
            var sim = new TerrainGridSim(40, 32, true);
            int waterBefore = sim.CountOf(TerrainCellState.Water);
            Assert.True(waterBefore > 80);

            // 浪弧式 Arc 冲刷：陆→水，持久留存（不还原）
            var arc = TerrainRewriteCore.PlanArc(8f, 16f, TerrainRewriteCore.WaveArcRadiusTiles, 0f,
                TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.LandToWater, 40, 32);
            var op = sim.BeginOp(arc, 3f, true);
            while (!op.AppliedDone) sim.ApplySlice(op, 96);
            Assert.True(op.AppliedCount > 60);
            Assert.True(sim.CountOf(TerrainCellState.Water) > waterBefore);
            Assert.False(TerrainRewriteCore.ShouldRestore(999f, op.RestoreAfterSeconds, op.Persist));
            Assert.Empty(op.RestoreQueue);
            int waterAfterArc = sim.CountOf(TerrainCellState.Water);

            // 水→陆 可原地还原
            int landBefore = sim.CountOf(TerrainCellState.Land);
            var w2l = TerrainRewriteCore.PlanCircle(10f, 11f, 4f, TerrainRewriteKind.WaterToLand, 40, 32);
            var op2 = sim.BeginOp(w2l, 1f, false);
            while (!op2.AppliedDone) sim.ApplySlice(op2, 64);
            Assert.True(op2.AppliedCount > 0);
            Assert.True(sim.CountOf(TerrainCellState.Land) > landBefore);
            while (!op2.RestoreDone) sim.RestoreSlice(op2, 64);
            Assert.Equal(waterAfterArc, sim.CountOf(TerrainCellState.Water));
            // 持久留存的 Arc 仍在（未被误还原）
            Assert.True(sim.CountOf(TerrainCellState.Water) > waterBefore);
        }

        [Fact]
        public void TerrainRewrite_PerFrameLimits_And_NoOpSkipsSnapshot()
        {
            var sim = new TerrainGridSim(20, 20, false); // 全陆地
            var plan = TerrainRewriteCore.PlanCircle(10f, 10f, 5f, TerrainRewriteKind.Scorch, 20, 20);
            var op = sim.BeginOp(plan, 10f, false);
            Assert.Equal(TerrainRewriteCore.DefaultRestoreSeconds, TerrainRewriteCore.ClampRestoreSeconds(0f), 3);

            // 同一格先 Scorch 再 Scorch：第二次不生效、不重复记快照
            while (!op.AppliedDone) sim.ApplySlice(op, 200);
            int firstApplied = op.AppliedCount;
            Assert.True(firstApplied > 0);
            int savedBefore = op.Saved.Count;

            var again = sim.BeginOp(TerrainRewriteCore.PlanCircle(10f, 10f, 5f, TerrainRewriteKind.Scorch, 20, 20), 10f, false);
            while (!again.AppliedDone) sim.ApplySlice(again, 200);
            Assert.Equal(0, again.AppliedCount);
            Assert.Empty(again.Saved);
            Assert.Equal(savedBefore, op.Saved.Count);
            // 越界目标跳过，不抛
            var edge = sim.BeginOp(TerrainRewriteCore.PlanCircle(0f, 0f, 6f, TerrainRewriteKind.Lava, 20, 20), 5f, false);
            while (!edge.AppliedDone) sim.ApplySlice(edge, 50);
            Assert.True(edge.AppliedCount > 0);
            for (int i = 0; i < edge.Saved.Count; i++)
            {
                Assert.InRange(edge.Saved[i].X, 0, 19);
                Assert.InRange(edge.Saved[i].Y, 0, 19);
            }
        }

        // ---------- 能力 1-b：目标连锁（多目标逐跳接通 / 死亡断跳 / 超时收尾 / 预算内） ----------

        [Fact]
        public void Chain_FourHops_IgniteInOrder_NodesActivateSequentially()
        {
            float[] tx = { 0f, 8f, 16f, 24f, 32f };
            float[] ty = { 0f, 1f, -1f, 1f, 0f };
            TrailRequest req = TrailRequest.FromActorChain(tx, ty, BigFxElement.Thunder, 4.5f, 9);
            Assert.True(req.Sequential);
            Assert.Equal(5, req.NodeActorBound.Length);
            for (int i = 0; i < req.NodeActorBound.Length; i++) Assert.True(req.NodeActorBound[i]);

            TrailPlan plan = TrailPlan.Build(req);
            Assert.NotNull(plan);
            Assert.Equal(5, plan.NodeCount);
            Assert.True(plan.Chained);
            Assert.Equal(4, plan.SegmentStartSeconds.Length);
            Assert.Equal(0f, plan.SegmentStartSeconds[0], 3);
            for (int i = 1; i < 4; i++) Assert.True(plan.SegmentStartSeconds[i] > plan.SegmentStartSeconds[i - 1]);
            // 末跳必须在前 70% 链窗内点亮（默认 ChainWindow=0.55，夹在 0.20–0.70）
            Assert.True(plan.SegmentStartSeconds[3] <= 0.70f * plan.DurationSeconds + 1e-4f);
            Assert.True(plan.WithinSpec);
            Assert.True(plan.LengthTiles <= TrailPlan.MaxChainSpanTiles);

            // 起势瞬间：只有第 0 段亮 → 节点 0（施法者）与节点 1（第一目标）激活，节点 2 起未激活
            Assert.Equal(1, plan.LitSegmentCount(0.05f));
            Assert.True(plan.NodeActive(0.05f, 0));
            Assert.True(plan.NodeActive(0.05f, 1));
            Assert.False(plan.NodeActive(0.05f, 2));
            // 逐跳：第 hop 段起点一到，已亮段数 = hop+1，该段两端节点激活，更后面的节点仍未激活
            for (int hop = 1; hop <= 3; hop++)
            {
                float t = plan.SegmentStartSeconds[hop] + 0.001f;
                Assert.Equal(hop + 1, plan.LitSegmentCount(t));
                Assert.True(plan.NodeActive(t, hop));
                Assert.True(plan.NodeActive(t, hop + 1));
                if (hop + 2 < plan.NodeCount) Assert.False(plan.NodeActive(t, hop + 2));
            }
            // 点亮瞬间有爬升：刚点亮 < 爬满（SegmentRampSeconds 之后 = 1）
            float justOn = plan.SegmentStartSeconds[2] + 0.001f;
            Assert.True(plan.SegmentRamp(justOn, 2) < 1f);
            Assert.Equal(1f, plan.SegmentRamp(plan.SegmentStartSeconds[2] + TrailPlan.SegmentRampSeconds + 0.01f, 2), 3);
            Assert.Equal(0f, plan.SegmentRamp(0.01f, 3), 3);
            // 已亮弧长 = 已接通各段长度之和（脉冲只在已亮段游走）
            Assert.Equal(plan.SegmentLengthsPx[0], plan.LitArcLengthPx(0.05f), 2);
            Assert.Equal(plan.LengthPx, plan.LitArcLengthPx(plan.DurationSeconds * 0.8f), 1);
        }

        [Fact]
        public void Chain_SpanLimit_40Tiles_WhileLegacyTrailStays30()
        {
            // 连锁单链放宽到 40 格
            TrailPlan ok = TrailPlan.Build(TrailRequest.FromActorChain(new[] { 0f, 38f }, new float[2], BigFxElement.Thunder, 4.5f, 1));
            Assert.NotNull(ok);
            Assert.True(ok.WithinSpec);
            Assert.InRange(ok.LengthTiles, 37.5f, 38.5f);
            TrailPlan tooLong = TrailPlan.Build(TrailRequest.FromActorChain(new[] { 0f, 42f }, new float[2], BigFxElement.Thunder, 4.5f, 1));
            Assert.NotNull(tooLong);
            Assert.False(tooLong.WithinSpec);
            // 非连锁旧轨迹仍按 30 格上限，且全线同亮（SegmentStartSeconds 全 0）
            TrailRequest legacyReq = TrailRequest.FromTileOffsets(new[] { 0f, 34f }, new float[2], BigFxElement.Thunder, 4f, 1);
            TrailPlan legacy = TrailPlan.Build(legacyReq);
            Assert.False(legacy.Chained);
            Assert.False(legacy.WithinSpec);
            Assert.Equal(0f, legacy.SegmentStartSeconds[0], 3);
            TrailPlan legacyOk = TrailPlan.Build(TrailRequest.FromTileOffsets(new[] { 0f, 20f }, new float[2], BigFxElement.Thunder, 4f, 1));
            Assert.Equal(1, legacyOk.LitSegmentCount(0f));
        }

        [Fact]
        public void Chain_TargetDiesMidway_StopsAtLastValidHop_NoCrash()
        {
            // 5 节点，第 2 跳目标（节点 index 2）中途死亡：运行时把死节点坐标冻结在最后有效位置，
            // 并写入 StopSegmentExclusive = 死亡节点索引 → 后续段不再点亮，重建计划不崩。
            float[] tx = { 0f, 8f, 16f, 24f, 32f };
            float[] ty = { 0f, 0f, 0f, 0f, 0f };
            TrailRequest req = TrailRequest.FromActorChain(tx, ty, BigFxElement.Thunder, 4.5f, 3);
            TrailPlan plan = TrailPlan.Build(req);
            plan.StopSegmentExclusive = 2;
            float late = plan.DurationSeconds * 0.9f;
            Assert.True(plan.SegmentLit(late, 0));
            Assert.True(plan.SegmentLit(late, 1));
            Assert.False(plan.SegmentLit(late, 2));
            Assert.False(plan.SegmentLit(late, 3));
            Assert.Equal(2, plan.LitSegmentCount(late));
            Assert.True(plan.NodeActive(late, 2));
            Assert.False(plan.NodeActive(late, 3));
            Assert.Equal(plan.SegmentLengthsPx[0] + plan.SegmentLengthsPx[1], plan.LitArcLengthPx(late), 2);

            // 死节点冻结到与上一节点同点（零长度段）：Build 不抛、节点数不变、截断仍生效
            float[] frozenX = { 0f, 8f, 16f, 16f, 32f };
            TrailPlan stopped = TrailPlan.Build(TrailRequest.FromActorChain(frozenX, ty, BigFxElement.Thunder, 4.5f, 3));
            Assert.NotNull(stopped);
            Assert.Equal(5, stopped.NodeCount);
            Assert.Equal(0f, stopped.SegmentLengthsPx[2], 3);
            stopped.StopSegmentExclusive = 2;
            Assert.Equal(2, stopped.LitSegmentCount(stopped.DurationSeconds * 0.9f));
            Assert.Equal(0f, stopped.SegmentRamp(stopped.DurationSeconds * 0.9f, 2), 3);
        }

        [Fact]
        public void Chain_Timeout_DrainsToZero_AllHopsStartedWithinWindow()
        {
            TrailPlan plan = TrailPlan.Build(TrailRequest.FromActorChain(
                new[] { 0f, 8f, 16f, 24f }, new[] { 0f, 0f, 0f, 0f }, BigFxElement.Thunder, 4f, 5));
            Assert.Equal(3, plan.SegmentStartSeconds.Length);
            Assert.True(plan.SegmentStartSeconds[2] <= 0.70f * plan.DurationSeconds + 1e-4f);
            Assert.Equal(3, plan.LitSegmentCount(plan.SegmentStartSeconds[2] + 0.01f));
            // 寿命中段满亮、到点归零、超时不复活
            Assert.True(TrailPlan.Envelope(plan.DurationSeconds * 0.3f, plan.DurationSeconds) > 0.99f);
            Assert.Equal(0f, TrailPlan.Envelope(plan.DurationSeconds, plan.DurationSeconds), 3);
            Assert.Equal(0f, TrailPlan.Envelope(plan.DurationSeconds + 0.5f, plan.DurationSeconds), 3);
            Assert.Equal(0f, TrailPlan.Envelope(plan.DurationSeconds + 10f, plan.DurationSeconds), 3);
        }

        [Fact]
        public void Chain_GridBounds_TilesCoverWholeChainWithinCanvasLimit()
        {
            // 4 跳折线、总跨 ~32 格：网格列 ≤6、行 ≤3、瓦片 ≤18（构造期网格上限，不做运行时预算裁剪）。
            float[] tx = { 0f, 8f, 16f, 24f, 32f };
            float[] ty = { 0f, 2f, -2f, 2f, 0f };
            TrailPlan plan = TrailPlan.Build(TrailRequest.FromActorChain(tx, ty, BigFxElement.Thunder, 4.5f, 11));
            Assert.NotNull(plan);
            Assert.InRange(plan.Cols, 1, TiledFxGeometry.MaxTileColumns);
            Assert.InRange(plan.Rows, 1, TiledFxGeometry.MaxTileRows);
            int tiles = plan.Cols * plan.Rows;
            Assert.True(tiles <= TiledFxGeometry.MaxTileCount);
            // 瓦片网格按包围盒 + 双侧 40px 留边铺满：整条链（含节点电环）必落在瓦片内
            float needW = (plan.MaxX - plan.MinX) + 2f * TrailPlan.MarginPx;
            float needH = (plan.MaxY - plan.MinY) + 2f * TrailPlan.MarginPx;
            Assert.True(plan.Cols * TiledFxGeometry.TileW >= needW - 0.01f);
            Assert.True(plan.Rows * TiledFxGeometry.TileH >= needH - 0.01f);
            Assert.Equal(plan.MinX - TrailPlan.MarginPx, plan.GridLeft, 2);
            Assert.Equal(plan.MinY - TrailPlan.MarginPx, plan.GridTop, 2);
        }

        // ---------- 单系边界：火只改地面、水只改水面（互不越界） ----------

        [Fact]
        public void TerrainRewrite_ScorchCircle_TouchesLandOnly_NeverWater()
        {
            var sim = new TerrainGridSim(40, 32, true);
            int waterBefore = sim.CountOf(TerrainCellState.Water);
            int landBefore = sim.CountOf(TerrainCellState.Land);
            int pitBefore = sim.CountOf(TerrainCellState.Pit);
            // 圈压在河带上（demo 河带在 y≈11 附近）：陆地变焦土，水面格原样跳过
            var op = sim.BeginOp(TerrainRewriteCore.PlanCircle(20f, 11f, TerrainRewriteCore.ScorchCircleRadiusTiles,
                TerrainRewriteKind.Scorch, 40, 32), TerrainRewriteCore.DefaultRestoreSeconds, false);
            while (!op.AppliedDone) sim.ApplySlice(op, 256);
            Assert.True(op.AppliedCount > 0);
            Assert.Equal(waterBefore, sim.CountOf(TerrainCellState.Water));
            Assert.Equal(pitBefore, sim.CountOf(TerrainCellState.Pit));
            Assert.True(sim.CountOf(TerrainCellState.Scorched) > 0);
            Assert.True(sim.CountOf(TerrainCellState.Land) < landBefore);
            // 每一格被改写的格，初始状态必须是陆地（火不碰水）
            for (int i = 0; i < op.Saved.Count; i++)
                Assert.Equal(TerrainCellState.Land, op.Saved[i].State);
            while (!op.RestoreDone) sim.RestoreSlice(op, 256);
            Assert.Equal(0, sim.CountOf(TerrainCellState.Scorched));
            Assert.Equal(waterBefore, sim.CountOf(TerrainCellState.Water));
            Assert.Equal(landBefore, sim.CountOf(TerrainCellState.Land));
        }

        [Fact]
        public void TerrainRewrite_WaveArc_WaterToLand_TouchesWaterOnly_NoScorch()
        {
            var sim = new TerrainGridSim(40, 32, true);
            int waterBefore = sim.CountOf(TerrainCellState.Water);
            int landBefore = sim.CountOf(TerrainCellState.Land);
            // 浪弧落在河带上：只把水面改成陆（水→陆），陆地/焦土一格不动
            var op = sim.BeginOp(TerrainRewriteCore.PlanArc(4f, 11f, TerrainRewriteCore.WaveArcRadiusTiles,
                0f, TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.WaterToLand, 40, 32),
                TerrainRewriteCore.DefaultRestoreSeconds, false);
            while (!op.AppliedDone) sim.ApplySlice(op, 256);
            Assert.True(op.AppliedCount > 0);
            for (int i = 0; i < op.Saved.Count; i++)
                Assert.Equal(TerrainCellState.Water, op.Saved[i].State);
            Assert.Equal(landBefore + op.AppliedCount, sim.CountOf(TerrainCellState.Land));
            Assert.Equal(waterBefore - op.AppliedCount, sim.CountOf(TerrainCellState.Water));
            Assert.Equal(0, sim.CountOf(TerrainCellState.Scorched));
            while (!op.RestoreDone) sim.RestoreSlice(op, 256);
            Assert.Equal(waterBefore, sim.CountOf(TerrainCellState.Water));
            Assert.Equal(landBefore, sim.CountOf(TerrainCellState.Land));
        }

    }
}
#endif