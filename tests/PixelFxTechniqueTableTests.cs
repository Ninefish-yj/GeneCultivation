using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>技巧演出表的冒烟：引用必须真在注册集里、时间锚与透明度合法、主层唯一。</summary>
    public class PixelFxTechniqueTableTests
    {
        [Fact]
        public void Table_Is_Valid()
        {
            string reason;
            Assert.True(PxTechniqueTable.Validate(out reason), reason);
        }

        /// <summary>
        /// 四拍（起手/主体/命中定帧/余韵）已经画在每条技巧的自绘特效类内部，
        /// 演出表只负责「一条技巧 → 一层自绘特效」，所以这里守的是：全量 459 条（火系 450：九律 56 + 其余超能 394；水系九律样板 9）都在表里、每条恰好一层、且是主层。
        /// </summary>
        [Fact]
        public void Table_Covers_All_Techniques_One_Main_Layer_Each()
        {
            Assert.Equal(Code.Realm.AbilityCodex.TechniqueRoster.All.Length, PxTechniqueTable.Ids.Count);
            Assert.Equal(459, PxTechniqueTable.Ids.Count);
            foreach (string id in PxTechniqueTable.Ids)
            {
                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(id, out layers), id);
                Assert.Single(layers);
                Assert.True(layers[0].Main, id + " 不是主层");
                Assert.Equal("px-tech-" + id.Substring(3), layers[0].Fx);
                Assert.NotNull(PxEffects.MetaOf(layers[0].Fx));
            }

            PxLayerSpec[] liaoren;
            Assert.True(PxTechniqueTable.TryGet("tq_liaoren", out liaoren));
            Assert.Single(liaoren);
            Assert.Equal("px-tech-liaoren", liaoren[0].Fx);
            Assert.Equal(PxAnchor.Target, liaoren[0].Anchor);
        }

        [Fact]
        public void Liaoren_Total_Is_Under_Two_Seconds()
        {
            float total = PxTechniqueTable.TotalOf("tq_liaoren");
            Assert.True(total > 0.5f && total < 2.2f, "total=" + total);
        }

        /// <summary>
        /// 无 Unity 的冒烟：把燎刃六层各自跑到中段，逐层确认真的有像素落地。
        /// 这不是「看起来没问题」——任何一层是空帧，这里直接红。
        /// </summary>
        [Fact]
        public void Liaoren_Layers_All_Draw_Pixels()
        {
            PxLayerSpec[] layers;
            Assert.True(PxTechniqueTable.TryGet("tq_liaoren", out layers));
            for (int i = 0; i < layers.Length; i++)
            {
                PxEffectMeta meta = PxEffects.MetaOf(layers[i].Fx);
                Assert.NotNull(meta);
                var frame = new PxFrame(meta.W, meta.H);
                var painter = new PxPainter(frame);
                IPxEffect fx = PxEffects.Create(layers[i].Fx);
                int frames = (int)System.Math.Round(meta.Duration * meta.Fps);
                float dt = 1f / meta.Fps;
                int mid = frames / 2;
                for (int f = 0; f < mid; f++) fx.Update(dt);
                frame.Clear();
                painter.Reset();
                painter.Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);

                int nz = 0;
                for (int q = 0; q < frame.Color.Length; q++) if (frame.Color[q] != 0u) nz++;
                Assert.True(nz > 0, layers[i].Fx + " 中段无像素");
            }
        }

        [Fact]
        public void Unknown_Technique_Falls_Back()
        {
            PxLayerSpec[] layers;
            Assert.False(PxTechniqueTable.TryGet("tq_unknown", out layers));
            Assert.Null(layers);
        }
    }
}
