#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 动作原型节拍轨 + 共享火元素图集的约定测试。
    /// 这两层是 B1–B4 量产的公共地基：边界算错会让所有条目的阶段帧号整体偏移，
    /// 图集若不是索引帧则 450 条色板必然串色，所以都锁在测试里。
    /// </summary>
    public class PixelFxArchetypeTests
    {
        [Fact]
        public void Archetypes_CoverAllFiveWithNames()
        {
            Assert.Equal(5, PxActionArchetype.Count);
            for (int i = 0; i < PxActionArchetype.Count; i++)
            {
                var a = (PxArchetype)i;
                Assert.False(string.IsNullOrEmpty(PxActionArchetype.NameOf(a)));
                Assert.False(string.IsNullOrEmpty(PxActionArchetype.NameEnOf(a)));
                Assert.NotEqual("未知", PxActionArchetype.NameOf(a));
            }
        }

        [Theory]
        [InlineData(PxArchetype.WeaponSlash)]
        [InlineData(PxArchetype.PalmFinger)]
        [InlineData(PxArchetype.LegFoot)]
        [InlineData(PxArchetype.ProjectileSummon)]
        [InlineData(PxArchetype.DomainAura)]
        public void Bounds_AreMonotonicAndInsideUnitRange(PxArchetype pKind)
        {
            float prev = 0f;
            for (int i = 0; i < 4; i++)
            {
                var beat = (PxBeat)i;
                float a = PxActionArchetype.StartOf(pKind, beat);
                float z = PxActionArchetype.EndOf(pKind, beat);
                Assert.True(z > a, pKind + " 第 " + i + " 段长度为 0");
                Assert.True(a >= prev - 1e-5f);
                Assert.True(a >= 0f && z <= 1f + 1e-5f);
                prev = z;
            }
            Assert.Equal(1f, PxActionArchetype.EndOf(pKind, PxBeat.Afterglow), 4);
        }

        [Theory]
        [InlineData(PxArchetype.WeaponSlash, 0.10f, PxBeat.Windup)]
        [InlineData(PxArchetype.WeaponSlash, 0.30f, PxBeat.Main)]
        [InlineData(PxArchetype.WeaponSlash, 0.70f, PxBeat.Settle)]
        [InlineData(PxArchetype.WeaponSlash, 0.95f, PxBeat.Afterglow)]
        [InlineData(PxArchetype.DomainAura, 0.19f, PxBeat.Windup)]
        [InlineData(PxArchetype.DomainAura, 0.21f, PxBeat.Main)]
        [InlineData(PxArchetype.DomainAura, 0.63f, PxBeat.Settle)]
        [InlineData(PxArchetype.DomainAura, 0.87f, PxBeat.Afterglow)]
        public void BeatOf_FollowsBounds(PxArchetype pKind, float pU, PxBeat pWant)
        {
            Assert.Equal(pWant, PxActionArchetype.BeatOf(pKind, pU));
        }

        [Theory]
        [InlineData(1.5f, 30)]
        [InlineData(3.9f, 30)]
        [InlineData(0.75f, 30)]
        public void FrameCounts_SumToTotalFrames(float pDuration, int pFps)
        {
            int total = (int)Math.Round(pDuration * pFps);
            for (int k = 0; k < PxActionArchetype.Count; k++)
            {
                var a = (PxArchetype)k;
                int sum = 0;
                for (int i = 0; i < 4; i++)
                    sum += PxActionArchetype.FrameCount(a, (PxBeat)i, pDuration, pFps);
                Assert.Equal(total, sum);
            }
        }

        [Fact]
        public void FrameCounts_AreContiguous()
        {
            const float dur = 1.6f;
            const int fps = 30;
            for (int k = 0; k < PxActionArchetype.Count; k++)
            {
                var a = (PxArchetype)k;
                int cursor = 0;
                for (int i = 0; i < 4; i++)
                {
                    Assert.Equal(cursor, PxActionArchetype.FirstFrame(a, (PxBeat)i, dur, fps));
                    cursor += PxActionArchetype.FrameCount(a, (PxBeat)i, dur, fps);
                }
                Assert.Equal((int)Math.Round(dur * fps), cursor);
            }
        }

        [Fact]
        public void Units_EveryBeatHasAtLeastOneUnitFromAtlas()
        {
            for (int k = 0; k < PxActionArchetype.Count; k++)
            {
                for (int i = 0; i < 4; i++)
                {
                    string[] units = PxActionArchetype.UnitsOf((PxArchetype)k, (PxBeat)i);
                    Assert.NotNull(units);
                    Assert.NotEmpty(units);
                    foreach (string u in units) Assert.Contains(u, PxFireAtlas.All);
                }
            }
        }

        [Fact]
        public void Atlas_AllUnitsLoadAndHaveFrames()
        {
            // v3 图元精简后，单件可以是 1 帧（焰舌/直刺束/厚尾焰这类静态件），
            // 也可能是一串（弧的 9 个角度、爆开的 6 帧）。门禁改为：每件至少有 1 帧，
            // 且整套合计 ≥40 帧（防止有人把动图裁成单帧"省体积"）。
            int total = 0;
            foreach (string name in PxFireAtlas.All)
            {
                PxFrameBook b = PxFireAtlas.Get(name);
                Assert.True(b.Ready, name + " 帧书缺失");
                Assert.True(b.Count >= 1, name + " 帧数太少");
                // 整画布原样贴的整段动画书（longkou_flight / longkou_blast / phoenix_flight）锚就是 (0,0)，其余件锚必须在件内
                bool wholeCanvas = name == PxFireAtlas.DragonFlight || name == PxFireAtlas.DragonBlast
                    || name == PxFireAtlas.PhoenixFlight;
                Assert.True(wholeCanvas || (PxFireAtlas.AnchorX(name) > 0f && PxFireAtlas.AnchorY(name) > 0f),
                    name + " 缺少锚点");
                total += b.Count;
            }
            Assert.True(total >= 40, "图集合计帧数太少：" + total);
        }

        [Fact]
        public void Atlas_BooksAreIndexEncoded_NotBakedColors()
        {
            // 索引帧：非空像素的 R 通道必须是 17 的整数倍（= 色板序号 0..7 编码）。
            // 如果哪天有人把图集换成"烘焙某条色板"的版本，这条会立刻失败，
            // 因为那样 450 条各不相同的色板就必然串色。
            var painter = new PxPainter(new PxFrame(480, 270));
            foreach (string name in PxFireAtlas.All)
            {
                PxFrameBook b = PxFireAtlas.Get(name);
                Assert.True(b.Ready, name);
                var probe = new PxFrame(480, 270);
                var pp = new PxPainter(probe);
                // 用一条"序号=颜色"的身份色板贴图：画出来的颜色应当仍是 17 的倍数
                uint[] identity = new uint[8];
                for (int i = 0; i < 8; i++)
                    identity[i] = ((uint)255 << 24) | ((uint)(i * 17) << 16) | ((uint)(i * 17) << 8) | (uint)(i * 17);
                // 整画布原样贴的整龙书（锚 0,0）从画布左上角贴；其余件按锚点贴到 (240,200)
                bool wholeCanvas = PxFireAtlas.AnchorX(name) == 0f && PxFireAtlas.AnchorY(name) == 0f;
                float dx = wholeCanvas ? 0f : 240f, dy = wholeCanvas ? 0f : 200f;
                int ok = 0;
                for (int f = 0; f < b.Count; f++)
                {
                    probe.Clear();
                    pp.Reset();
                    pp.Place(240, 200);
                    b.BlitIndexed(pp, f, PxFireAtlas.AnchorX(name), PxFireAtlas.AnchorY(name),
                        dx, dy, 1f, 1f, identity, 1f);
                    for (int i = 0; i < probe.Color.Length; i++)
                    {
                        uint c = probe.Color[i];
                        if ((c >> 24) == 0) continue;
                        int r = (int)(c & 255u);
                        Assert.Equal(0, r % 17);
                        ok++;
                    }
                }
                Assert.True(ok > 0, name + " 所有帧都没有可见像素");
            }
            Assert.NotNull(painter);
        }

        [Fact]
        public void Atlas_BlitIndexed_RespectsPaletteOrdering()
        {
            // 同一条图元用"暗→亮"和"亮→暗"两条色板贴出来，亮部位置必须互换：
            // 这是"颜色随条目色板走"的最小证据。
            var b = PxFireAtlas.Get(PxFireAtlas.WhiteCore);
            uint[] darkFirst = { 0xFF000000u, 0xFF101010u, 0xFF202020u, 0xFF303030u,
                                 0xFF404040u, 0xFF505050u, 0xFF606060u, 0xFF707070u };
            uint[] lightFirst = { 0xFF707070u, 0xFF606060u, 0xFF505050u, 0xFF404040u,
                                  0xFF303030u, 0xFF202020u, 0xFF101010u, 0xFF000000u };
            long sumA = SumBlit(b, darkFirst);
            long sumB = SumBlit(b, lightFirst);
            Assert.True(sumA > 0 && sumB > 0);
            Assert.NotEqual(sumA, sumB);
        }

        private static long SumBlit(PxFrameBook pBook, uint[] pPal)
        {
            var f = new PxFrame(480, 270);
            var p = new PxPainter(f);
            p.Reset();
            p.Place(240, 200);
            pBook.BlitIndexed(p, 5, PxFireAtlas.AnchorX(PxFireAtlas.WhiteCore),
                PxFireAtlas.AnchorY(PxFireAtlas.WhiteCore), 240f, 200f, 3f, 3f, pPal, 1f);
            long sum = 0;
            for (int i = 0; i < f.Color.Length; i++)
            {
                uint c = f.Color[i];
                if ((c >> 24) == 0) continue;
                sum += (long)(c & 255u) + ((c >> 8) & 255u) + ((c >> 16) & 255u);
            }
            return sum;
        }
    }
}
#endif
