#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>v1.5.29/1.5.30：领域场与地面技巧/AoE 压在真实地表之上、单位之下；命中/主体/顶层在单位之上；辉光成对 +1；真实排序层解析不落默认层 0。</summary>
    public class PixelFxRenderLayerTests
    {
        [Fact]
        public void SemanticLayers_Order_FieldUnitGroundBelowUnits_HitsAndTopAboveUnits()
        {
            // 地面类：领域场 + 地面落点/AoE/爆炸都在 Ground 槽（真实地表之上、单位/树/建筑之下）。
            Assert.Equal(PxSortingSlot.Ground, PxRenderLayers.SlotOf(PxRenderLayer.Field));
            Assert.Equal(PxSortingSlot.Ground, PxRenderLayers.SlotOf(PxRenderLayer.UnitGround));
            Assert.True(PxRenderLayers.IsBelowUnits(PxRenderLayer.Field));
            Assert.True(PxRenderLayers.IsBelowUnits(PxRenderLayer.UnitGround));
            Assert.Equal(PxSortingSlot.Screen, PxRenderLayers.SlotOf(PxRenderLayer.Main));
            Assert.False(PxRenderLayers.IsBelowUnits(PxRenderLayer.Main));
            Assert.False(PxRenderLayers.IsBelowUnits(PxRenderLayer.Passive));

            // 领域场 < 地面技巧/AoE < 单位/树/建筑 < 被动/命中/主体/顶层
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.Field) < PxRenderLayers.CrossRankOf(PxRenderLayer.UnitGround));
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.UnitGround) < PxRenderLayers.UnitsCrossRank);
            Assert.True(PxRenderLayers.UnitsCrossRank < PxRenderLayers.CrossRankOf(PxRenderLayer.PassiveBack));
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.PassiveBack) < PxRenderLayers.CrossRankOf(PxRenderLayer.Passive));
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.Passive) < PxRenderLayers.CrossRankOf(PxRenderLayer.Overlay));
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.Overlay) < PxRenderLayers.CrossRankOf(PxRenderLayer.Main));
            Assert.True(PxRenderLayers.CrossRankOf(PxRenderLayer.Main) < PxRenderLayers.CrossRankOf(PxRenderLayer.Top));
        }

        [Fact]
        public void SemanticLayers_DefaultOrderInRange_AndLightPairPlusOne()
        {
            foreach (PxRenderLayer layer in System.Enum.GetValues(typeof(PxRenderLayer)))
            {
                int def = PxRenderLayers.DefaultOrderOf(layer);
                Assert.InRange(def, PxRenderLayers.MinOrderOf(layer), PxRenderLayers.MaxOrderOf(layer));
                Assert.Equal(def + 1, PxRenderLayers.LightOrderOf(layer));
                Assert.Equal(def + 1, PxRenderLayers.LightOrderAfter(def));
                Assert.True(PxRenderLayers.LightOrderOf(layer) <= PxRenderLayers.MaxOrderOf(layer) + 1);
                // 辉光与底色同排序槽（由 PxStage 复用 _sr.sortingLayerID），不会跨层分离。
                Assert.True(PxRenderLayers.DefaultOrderOf(layer) > 0 || PxRenderLayers.SlotOf(layer) == PxSortingSlot.Screen);
            }
            Assert.Equal(PxRenderLayers.GroundOrderBase + 8, PxRenderLayers.DefaultOrderOf(PxRenderLayer.Field));
            Assert.Equal(PxRenderLayers.UnitGroundOrderBase + 4, PxRenderLayers.DefaultOrderOf(PxRenderLayer.UnitGround));
            Assert.True(PxRenderLayers.DefaultOrderOf(PxRenderLayer.Field) < PxRenderLayers.DefaultOrderOf(PxRenderLayer.UnitGround));
            Assert.Equal(34, PxRenderLayers.DefaultOrderOf(PxRenderLayer.Main));
            Assert.Equal(1000, PxRenderLayers.DefaultOrderOf(PxRenderLayer.Top));
        }

        [Fact]
        public void SemanticLayers_GroundFallbackOrders_StayBelowUnits()
        {
            // 找不到低于 Objects 的排序层时，地面槽退化到 Objects：用负 order 仍压在真实单位之下。
            Assert.True(PxRenderLayers.FallbackOrderOf(PxRenderLayer.Field) < 0);
            Assert.True(PxRenderLayers.FallbackOrderOf(PxRenderLayer.UnitGround) < 0);
            Assert.True(PxRenderLayers.FallbackOrderOf(PxRenderLayer.Field) < PxRenderLayers.FallbackOrderOf(PxRenderLayer.UnitGround));
            Assert.Equal(PxRenderLayers.FallbackOrderOf(PxRenderLayer.UnitGround) + 1,
                PxRenderLayers.LightOrderAfter(PxRenderLayers.FallbackOrderOf(PxRenderLayer.UnitGround)));
            Assert.Contains("World.world", PxRenderLayers.SortingLayerNameOf(PxSortingSlot.Ground));
            Assert.Equal("Objects", PxRenderLayers.SortingLayerNameOf(PxSortingSlot.Units));
            Assert.Equal("MapOverlay", PxRenderLayers.SortingLayerNameOf(PxSortingSlot.Screen));
        }

        [Fact]
        public void WorldBoxSortingLayers_UseOrderValuesAndPreserveSignedIds()
        {
            var layers = new PxSortingLayers();
            layers.Add("Default", 0, 0);
            layers.Add("Tiles", -1131259751, 1);
            layers.Add("MapLayer", 1366750875, 2);
            layers.Add("EffectsBack", -990853939, 3);
            layers.Add("Objects", -22846121, 4);
            layers.Add("EffectsTop", -1663423247, 5);
            layers.Add("MapOverlay", 21272457, 6);
            int units = layers.ValidLayerId("Objects");
            Assert.Equal(-22846121, units);
            Assert.Equal(-1663423247, layers.ValidLayerId("EffectsTop"));
            Assert.Equal(21272457, layers.ValidLayerId("MapOverlay"));
            Assert.Equal(-1131259751, layers.FindLayerBelow(units, -1131259751));
            Assert.Equal(1366750875, layers.FindLayerBelow(units, null));
            Assert.Equal(1366750875, layers.FindLayerBelow(units, -1663423247));
            Assert.Throws<System.InvalidOperationException>(() => layers.ValidLayerId("Missing"));
        }

        [Fact]
        public void SortingLayerResolution_RealLayersOnly_AndPairedOrderInSource()
        {
            string root = System.AppContext.BaseDirectory;
            while (root != null && !System.IO.File.Exists(System.IO.Path.Combine(root, "Code", "Combat", "Fx", "PxStage.cs")))
                root = System.IO.Path.GetDirectoryName(root);
            Assert.NotNull(root);
            string core = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Combat", "Fx", "CombatFxCore.cs"));
            // 必须枚举原版真实 SortingLayer.layers；不再用 NameToID 后直接 IsValid（缺失名会返回 0 被当成默认有效层）。
            Assert.Contains("SortingLayer.layers", core);
            Assert.DoesNotContain("SortingLayer.NameToID", core);
            Assert.Contains("ValidLayerId", core);
            Assert.Contains("FindLayerBelow", core);
            Assert.Contains("GroundFallbackToUnits", core);
            string stage = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Combat", "Fx", "PxStage.cs"));
            Assert.Contains("ResolveSortingLayerId", stage);
            Assert.Contains("_sr.sortingLayerID = layerId;", stage);
            string tiled = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Combat", "Fx", "BigFx", "TiledFxTile.cs"));
            Assert.Contains("_sr.sortingLayerID = layerId;", tiled);
            Assert.Contains("GroundFallbackToUnits", stage);
            Assert.Contains("FallbackOrderOf", stage);
            Assert.Contains("LightOrderAfter(_baseOrder)", stage);
            Assert.DoesNotContain("LightOrderOf(_layer)", stage);
        }

        [Fact]
        public void SemanticLayers_DefaultAnchorRules()
        {
            Assert.Equal(PxAnchorRule.FootGround, PxRenderLayers.AnchorOf(PxRenderLayer.Field));
            Assert.Equal(PxAnchorRule.GroundPoint, PxRenderLayers.AnchorOf(PxRenderLayer.UnitGround));
            Assert.Equal(PxAnchorRule.SelfBody, PxRenderLayers.AnchorOf(PxRenderLayer.Passive));
            Assert.Equal(PxAnchorRule.SelfOrTarget, PxRenderLayers.AnchorOf(PxRenderLayer.Main));
            Assert.Equal(PxAnchorRule.Screen, PxRenderLayers.AnchorOf(PxRenderLayer.Top));
        }

        [Fact]
        public void DomainAnchor_FootXY_IgnoresChestOffsetJumpAndFlight()
        {
            // 地面点 x/y 原样；jump 位移、飞行高度、飞行标志与胸腹 +0.35 一律不参与。
            PxFootPoint f = PxDomainAnchor.GroundFoot(3.25f, 1.5f, 0.4f, 1.75f, 5.5f, true);
            Assert.Equal(3.25f, f.X);
            Assert.Equal(1.5f, f.Y);
            PxFootPoint g = PxDomainAnchor.GroundFoot(-2.0f, 4.0f, 0f, 0f, 0f, false);
            Assert.Equal(-2.0f, g.X);
            Assert.Equal(4.0f, g.Y);
        }

        [Fact]
        public void DomainAnchor_FollowTracksFootDisplacement()
        {
            var spawnFoot = new PxFootPoint(2f, 1f);
            var spawnPos = new PxFootPoint(2f, 1f); // 领域自脚底起播，偏移为 0
            PxFootPoint moved = PxDomainAnchor.FollowFoot(spawnPos, spawnFoot, new PxFootPoint(4.5f, 0.75f));
            Assert.Equal(4.5f, moved.X);
            Assert.Equal(0.75f, moved.Y);
            // 横向/纵向位移量严格等于脚底位移
            Assert.Equal(2.5f, moved.X - spawnFoot.X);
            Assert.Equal(-0.25f, moved.Y - spawnFoot.Y);
            // 非零起始偏移保持恒定（通用公式）
            PxFootPoint off = PxDomainAnchor.FollowFoot(new PxFootPoint(2f, 1.5f), spawnFoot, new PxFootPoint(4.5f, 0.75f));
            Assert.Equal(4.5f, off.X);
            Assert.Equal(1.25f, off.Y);
        }

        [Fact]
        public void DomainFieldMeta_PivotCentersEllipseAtFoot()
        {
            PxEffectMeta meta = PxEffects.MetaOf("px-tech-dm_sprite_001");
            Assert.NotNull(meta);
            Assert.Equal(PxTechDomainField.CenterX, meta.Ox);
            Assert.Equal(PxTechDomainField.CenterY, meta.Oy);
            Assert.Equal(0.5f, PxPlacement.PivotX(meta.W, meta.Ox), 6);
            Assert.Equal(1f - (float)meta.Oy / meta.H, PxPlacement.PivotY(meta.H, meta.Oy), 6);

            // 椭圆中心（= 画布原点 Ox,Oy）经 32px/格与领域缩放映射，精确落在脚底锚点。
            var view = new PxWorldView { Width = 640, Height = 480, PixelsPerTile = 32f, AnchorX = 320f, AnchorY = 360f };
            float ls = PxPlacement.LayerScale(meta.W, PxPlacement.FieldWorldTiles(meta.W, 5f, 174f));
            float vx, vy;
            PxWorldComposer.CanvasToView(view, meta, ls, meta.Ox, meta.Oy, out vx, out vy);
            Assert.Equal(320f, vx, 3);
            Assert.Equal(360f, vy, 3);
            int cx, cy;
            Assert.True(PxWorldComposer.TryMapViewPixel(view, meta, ls, 320, 360, out cx, out cy));
            Assert.Equal(meta.Ox, cx);
            Assert.Equal(meta.Oy, cy);
        }
    }
}
#endif
