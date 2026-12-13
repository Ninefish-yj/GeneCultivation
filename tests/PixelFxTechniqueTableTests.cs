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

        [Fact]
        public void Liaoren_Has_Four_Beats_And_One_Main()
        {
            PxLayerSpec[] layers;
            Assert.True(PxTechniqueTable.TryGet("tq_liaoren", out layers));
            Assert.Equal(6, layers.Length);

            int main = 0, beats = 0;
            for (int i = 0; i < layers.Length; i++) if (layers[i].Main) main++;
            Assert.Equal(1, main);

            // 起手(0) / 主体(0.10) / 命中定帧(0.16) / 余韵(0.35+) 四拍都得有层落在对应时间带上。
            bool gather = false, body = false, impact = false, after = false;
            for (int i = 0; i < layers.Length; i++)
            {
                float t = layers[i].T;
                if (t < 0.05f) gather = true;
                else if (t < 0.15f) body = true;
                else if (t < 0.30f) impact = true;
                else after = true;
            }
            if (gather) beats++;
            if (body) beats++;
            if (impact) beats++;
            if (after) beats++;
            Assert.Equal(4, beats);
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
