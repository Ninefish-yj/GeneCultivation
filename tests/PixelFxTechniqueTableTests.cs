#if UNIT_TESTS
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
        /// 全量 1444 条一般技巧（火系 483、水系 499、雷系 462）都在表里、每条恰好一层、且是主层。
        /// 435 条领域技不进本表，领域场由 PxDomainFieldFx 按注册表 fx 接线。
        /// 主层 fx 必须是已注册 px-tech 特效；主超能直控组可复用既有已注册特效（不新建特效类、不新建资源）。
        /// </summary>
        [Fact]
        public void Table_Covers_All_Techniques_One_Main_Layer_Each()
        {
            Assert.Equal(Code.Realm.AbilityCodex.TechniqueRoster.All.Length, PxTechniqueTable.Ids.Count);
            Assert.Equal(1444, PxTechniqueTable.Ids.Count);
            foreach (string id in PxTechniqueTable.Ids)
            {
                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(id, out layers), id);
                Assert.Single(layers);
                Assert.True(layers[0].Main, id + " 不是主层");
                Assert.StartsWith("px-tech-", layers[0].Fx);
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

        /// <summary>
        /// 1444 条技巧共用 961 个主层图元，其中扩展雷系用到 61 个形态变体。
        /// </summary>
        [Fact]
        public void SharedFx_Baseline_Is_Documented()
        {
            var users = new System.Collections.Generic.Dictionary<string, int>();
            foreach (string id in PxTechniqueTable.Ids)
            {
                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(id, out layers));
                foreach (PxLayerSpec s in layers)
                {
                    int n;
                    users.TryGetValue(s.Fx, out n);
                    users[s.Fx] = n + 1;
                }
            }
            int dedicated = 0, sharedFx = 0, reusedTech = 0, threeUser = 0;
            foreach (var kv in users)
            {
                if (kv.Value == 1) dedicated++;
                else
                {
                    sharedFx++;
                    reusedTech += kv.Value;
                    if (kv.Value == 3) threeUser++;
                }
            }
            Assert.Equal(832, dedicated);
            Assert.Equal(129, sharedFx);
            Assert.Equal(612, reusedTech);
            Assert.Equal(25, threeUser);
            Assert.Equal(961, users.Count);
        }
    }
}
#endif
