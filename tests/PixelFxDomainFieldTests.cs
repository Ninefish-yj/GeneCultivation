#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 全 435 条领域技「纯领域场」（AbilityDomainRegistry 全 290 条，全部合成领域，fx 一律 px-tech-dm_sprite_XXX：
    /// 火系 136 条 + 水系 145 条合成领域：九律 9（px-tech-dm_sprite_137..145）+ 水主 1（146）+ 泉脉链 6（147..152）+ 同源超能 120（153..272）+ 驭水链 9（273..281），384×288 贴地，WorldBox 像素画风）的契约、生命周期与像素画风硬约束测试：
    /// 画幅/贴地 pivot、常驻语义（Held / RequestClose / CloseDone）、展开→存续循环→收域三段的可见度与占幅；
    /// 像素画风：96×72 逻辑格（1 格 = 4×4 画布像素，无亚格细节）/ 限量同系色板（12~16 色真实出现）/ 不透明硬边（无半透明柔光）/
    /// 按分支色相：火系暖色（蓝 ≤ 红 + 8），水系冷色（红 ≤ 蓝 + 8）。
    /// 以下每条测试都遍历全部 290 个领域场（id 来自 AbilityDomainRegistry.All，435 条两两不同）。
    /// 造型逐帧无偏蓝/整段有像素的通用判据仍在 PixelFxTech37Tests 的 TechFxSelfTests 子类。
    /// </summary>
    public class PixelFxDomainFieldTests
    {
        /// <summary>全 435 条领域技对应的领域场 id（AbilityDomainRegistry.All 顺序：sprite_001…290）。</summary>
        internal static readonly string[] AllDomainFxIds = BuildDomainFxIds();

        private static string[] BuildDomainFxIds()
        {
            var list = new List<string>(AbilityDomainRegistry.All.Length);
            foreach (AbilityDomainSpec spec in AbilityDomainRegistry.All) list.Add(spec.FxId);
            return list.ToArray();
        }

        /// <summary>推进到 t 秒后画一帧（Draw 只读 _t/_closing/_closeAt，Update 只累加时间与判阈值）。</summary>
        private static PxFrame RenderAt(string id, float t, bool held = false, Action<IPxPersistentEffect> afterAdvance = null)
        {
            PxEffectMeta m = PxEffects.MetaOf(id);
            IPxEffect fx = PxEffects.Create(id);
            var pf = (IPxPersistentEffect)fx;
            pf.Held = held;
            fx.Update(t);
            if (afterAdvance != null) afterAdvance(pf);
            var buf = new PxFrame(m.W, m.H);
            var p = new PxPainter(buf);
            p.Reset();
            p.Place(m.Ox, m.Oy);
            fx.DrawBack(p);
            fx.Draw(p);
            return buf;
        }

        private static int CountNonZero(PxFrame f)
        {
            int n = 0;
            foreach (uint c in f.Color) if (c != 0u) n++;
            return n;
        }

        private static void Bounds(PxFrame f, out int minX, out int maxX, out int minY, out int maxY)
        {
            minX = f.W; maxX = -1; minY = f.H; maxY = -1;
            for (int y = 0; y < f.H; y++)
                for (int x = 0; x < f.W; x++)
                    if (f.Color[y * f.W + x] != 0u)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
        }

        [Fact]
        public void DomainFxIds_AreAll281DomainsAndRegistered()
        {
            Assert.Equal(435, AllDomainFxIds.Length);
            Assert.Equal(435, new HashSet<string>(AllDomainFxIds).Count);
            foreach (string id in AllDomainFxIds)
            {
                Assert.True(id.StartsWith("px-tech-"), id);
                Assert.NotNull(PxEffects.MetaOf(id));
                Assert.NotNull(PxEffects.Create(id));
            }
        }

        [Fact]
        public void Meta_IsGroundField_384x288_PivotAtDiskCenter()
        {
            Assert.NotNull(PxEffects.MetaOf("px-tech-dm_sprite_001"));
            Assert.Same(PxTechLiuwen.Meta, PxEffects.MetaOf("px-tech-dm_sprite_001"));
            foreach (string id in AllDomainFxIds)
            {
                PxEffectMeta m = PxEffects.MetaOf(id);
                Assert.True(m != null, id + " 未注册");
                Assert.Equal(384, m.W);
                Assert.Equal(288, m.H);
                Assert.Equal(192, m.Ox);
                Assert.Equal(148, m.Oy);
                Assert.Equal(30, m.Fps);
                Assert.Equal(4.2f, m.Duration, 3);
                Assert.Equal("ground", m.Bg);
            }
        }

        [Fact]
        public void IsPersistent_And_DomainFieldContract()
        {
            foreach (string id in AllDomainFxIds)
            {
                IPxEffect fx = PxEffects.Create(id);
                var field = Assert.IsAssignableFrom<IPxDomainFieldEffect>(fx);
                var persist = Assert.IsAssignableFrom<IPxPersistentEffect>(fx);
                Assert.True(PxEffects.IsPersistent(id), id + " 应注册为常驻层");
                Assert.False(persist.Held);
                Assert.False(persist.CloseDone);
                // 领域圈（主环 ρ=1）直径占画幅 ≥90%（174px → 348/384 = 90.6%）
                Assert.Equal(PxTechDomainField.RX * PxTechDomainField.Block, field.DiskRadiusPx, 2);
                Assert.Equal(174f, field.DiskRadiusPx, 2);
                Assert.True(2f * field.DiskRadiusPx / 384f >= 0.90f);
            }
            // 普通一次性技巧不是常驻层
            Assert.False(PxEffects.IsPersistent("px-tech-huozhong"));
        }

        [Fact]
        public void SustainFrame_SpansAtLeast90PercentWidth_AndStaysInsideCanvas()
        {
            var errs = new List<string>();
            foreach (string id in AllDomainFxIds)
            {
                PxFrame f = RenderAt(id, 2.0f, true);
                int minX, maxX, minY, maxY;
                Bounds(f, out minX, out maxX, out minY, out maxY);
                if (!(maxX > minX && maxY > minY)) { errs.Add(id + " 存续帧无像素"); continue; }
                int w = maxX - minX + 1, h = maxY - minY + 1;
                if (w < (int)(384 * 0.90f)) errs.Add(id + " 横向占幅不足 90%：" + w);
                if (h < (int)(288 * 0.68f)) errs.Add(id + " 纵向占幅不足 68%：" + h);
                // 贴画布内不触边（上下留焰头 / 余烬上升空间）
                if (!(minX >= 4 && maxX <= 384 - 5)) errs.Add(id + " 横向触边：" + minX + ".." + maxX);
                if (!(minY >= 4 && maxY <= 288 - 5)) errs.Add(id + " 纵向触边：" + minY + ".." + maxY);
                // 盘心（贴地 pivot）必须是领域内部而非空白（场心落在施法者脚下）
                if (f.Color[PxTechDomainField.CenterY * 384 + PxTechDomainField.CenterX] == 0u) errs.Add(id + " 盘心空白");
            }
            Assert.True(errs.Count == 0, string.Join("; ", errs));
        }

        [Fact]
        public void Open_GrowsFromCenter_ToFullField()
        {
            foreach (string id in AllDomainFxIds)
            {
                int early = CountNonZero(RenderAt(id, 0.05f, true));
                int mid = CountNonZero(RenderAt(id, 0.25f, true));
                int full = CountNonZero(RenderAt(id, 1.30f, true));
                Assert.True(early > 0, id + " 展开初段无像素");
                Assert.True(early < mid, id + " 展开段应逐帧胀开：" + early + " → " + mid);
                Assert.True(mid < full, id + " 展开中段应小于满幅：" + mid + " → " + full);
            }
        }

        [Fact]
        public void Held_KeepsSustainLoop_WellPastNominalDuration()
        {
            foreach (string id in AllDomainFxIds)
                foreach (float t in new[] { 6f, 11.5f, 23f, 61f })
                {
                    IPxEffect fx = PxEffects.Create(id);
                    var pf = (IPxPersistentEffect)fx;
                    pf.Held = true;
                    fx.Update(t);
                    Assert.False(pf.CloseDone, id + " 常驻层在 " + t + "s 不应自动收尾");
                    PxEffectMeta m = PxEffects.MetaOf(id);
                    var buf = new PxFrame(m.W, m.H);
                    var p = new PxPainter(buf);
                    p.Reset(); p.Place(m.Ox, m.Oy);
                    fx.Draw(p);
                    Assert.True(CountNonZero(buf) > 384 * 288 / 4, id + " 常驻层在 " + t + "s 应仍在显示领域场");
                }
        }

        private static long Brightness(PxFrame f)
        {
            long sum = 0;
            foreach (uint c in f.Color)
                sum += (long)(c & 255u) + ((c >> 8) & 255u) + ((c >> 16) & 255u);
            return sum;
        }

        [Fact]
        public void Held_Sustain_Breathes_AndStaysGrounded()
        {
            // 存续循环：呼吸明灭——bt=t-OpenDur，1.25s 一周期：峰（bt=0.625 → t=1.675）比谷（bt=1.25 → t=2.3）整体更亮，且不上下漂移（贴地）
            var errs = new List<string>();
            foreach (string id in AllDomainFxIds)
            {
                PxFrame high = RenderAt(id, 1.675f, true);
                PxFrame low = RenderAt(id, 2.30f, true);
                double ratio = (double)Brightness(high) / Math.Max(1L, Brightness(low));
                if (ratio < 1.03 || ratio > 1.30) errs.Add(id + " 呼吸亮度比越界：" + ratio.ToString("F3"));

                int minXl, maxXl, minYl, maxYl, minXh, maxXh, minYh, maxYh;
                Bounds(low, out minXl, out maxXl, out minYl, out maxYl);
                Bounds(high, out minXh, out maxXh, out minYh, out maxYh);
                if (Math.Abs(maxYl - maxYh) > 6) errs.Add(id + " 底沿漂移：" + Math.Abs(maxYl - maxYh));
                if (Math.Abs(minXl - minXh) > 6) errs.Add(id + " 左沿漂移：" + Math.Abs(minXl - minXh));
                if (Math.Abs(maxXl - maxXh) > 6) errs.Add(id + " 右沿漂移：" + Math.Abs(maxXl - maxXh));
                if (Math.Abs(minYl - minYh) > 6) errs.Add(id + " 顶沿漂移：" + Math.Abs(minYl - minYh));

                // 存续段确有逐帧动效（相隔 0.3s 两帧不完全一样）
                PxFrame a = RenderAt(id, 2.0f, true);
                PxFrame b = RenderAt(id, 2.3f, true);
                int diff = 0;
                for (int i = 0; i < a.Color.Length; i++) if (a.Color[i] != b.Color[i]) diff++;
                if (diff <= 200) errs.Add(id + " 存续段动效不足：" + diff);
            }
            Assert.True(errs.Count == 0, string.Join("; ", errs));
        }

        [Fact]
        public void RequestClose_PlaysCloseOut_ThenCloseDone_AndIsIdempotent()
        {
            foreach (string id in AllDomainFxIds)
            {
                IPxEffect fx = PxEffects.Create(id);
                var pf = (IPxPersistentEffect)fx;
                pf.Held = true;
                fx.Update(3.0f);
                Assert.False(pf.CloseDone, id);

                pf.RequestClose();
                Assert.False(pf.CloseDone, id);            // 刚发收域：仍在演收域段
                fx.Update(0.30f);
                Assert.False(pf.CloseDone, id);            // 收域中
                fx.Update(PxTechDomainField.CloseDur + 0.10f);
                Assert.True(pf.CloseDone, id);             // 收域演完 → 可摘层

                // 收域后保持完成态；重复 RequestClose 不改写
                float doneAt = 3.0f + 0.30f + PxTechDomainField.CloseDur + 0.10f;
                pf.RequestClose();
                fx.Update(1.0f);
                Assert.True(pf.CloseDone, id);
                Assert.True(fx.Elapsed() >= doneAt, id);
            }
        }

        [Fact]
        public void RequestClose_ShrinksFieldToCenter_AndLastFrameStillVisible()
        {
            foreach (string id in AllDomainFxIds)
            {
                PxEffectMeta m = PxEffects.MetaOf(id);
                int sustain = CountNonZero(RenderAt(id, 2.0f, true));

                IPxEffect fx = PxEffects.Create(id);
                var pf = (IPxPersistentEffect)fx;
                pf.Held = true;
                fx.Update(2.0f);
                pf.RequestClose();
                fx.Update(0.30f);                       // 收域中段：向心缩回
                int midCount = PaintCount(fx, m);
                Assert.True(midCount > 0 && midCount < sustain, id + " 收域中段应比存续时小：" + midCount + " vs " + sustain);

                fx.Update(PxTechDomainField.CloseDur - 0.30f - 1f / 30f);   // 收域末帧
                int endCount = PaintCount(fx, m);
                Assert.True(endCount > 0, id + " 收域末帧不应是空帧（余环残光）");
                Assert.True(endCount < sustain * 0.35f, id + " 收域末帧应已缩回淡出：" + endCount + " vs " + sustain);
            }
        }

        private static int PaintCount(IPxEffect fx, PxEffectMeta m)
        {
            var buf = new PxFrame(m.W, m.H);
            var p = new PxPainter(buf);
            p.Reset();
            p.Place(m.Ox, m.Oy);
            fx.Draw(p);
            return CountNonZero(buf);
        }

        [Fact]
        public void NonHeld_AutoClosesAtNominalDuration()
        {
            foreach (string id in AllDomainFxIds)
            {
                IPxEffect fx = PxEffects.Create(id);
                var pf = (IPxPersistentEffect)fx;
                Assert.False(pf.Held, id);
                fx.Update(PxTechDomainField.NominalDuration - PxTechDomainField.CloseDur - 0.05f);
                Assert.False(pf.CloseDone, id);           // 存续段末尾还没开始收
                fx.Update(0.20f);
                Assert.False(pf.CloseDone, id);           // 刚进收域
                fx.Update(PxTechDomainField.CloseDur + 0.05f);
                Assert.True(pf.CloseDone, id);            // 走到名义时长自动收尽
            }
        }

        [Fact]
        public void PixelGrid_Is96x72LogicalBlocks_NoSubBlockDetail()
        {
            // WorldBox 像素画风硬约束：整幅画只在 96×72 逻辑格（每格 4×4 画布像素）上作画——
            // 每个 4×4 块内 16 个像素必须完全相同（无抗锯齿、无亚格渐变/柔光）。
            const int B = PxTechDomainField.Block;
            Assert.Equal(PxTechDomainField.GridW * B, 384);
            Assert.Equal(PxTechDomainField.GridH * B, 288);
            foreach (string id in AllDomainFxIds)
                foreach (float t in new[] { 0.25f, 0.6f, 2.0f, 3.9f })
                {
                    PxFrame f = RenderAt(id, t, true);
                    for (int gy = 0; gy < PxTechDomainField.GridH; gy++)
                        for (int gx = 0; gx < PxTechDomainField.GridW; gx++)
                        {
                            uint c0 = f.Color[(gy * B) * f.W + gx * B];
                            for (int j = 0; j < B; j++)
                                for (int i = 0; i < B; i++)
                                    if (f.Color[(gy * B + j) * f.W + gx * B + i] != c0)
                                        Assert.Fail(id + " t=" + t + " 逻辑格 (" + gx + "," + gy + ") 内出现亚格细节（非 4×4 整块）");
                        }
                }
        }

        [Fact]
        public void Palette_IsLimitedWarmHardEdged_NoSoftGlow()
        {
            // 限量同系色板：12~16 色（每幅 14 色定义、画面真实出现 12~16 色）；全部不透明硬边（alpha=255，无半透明柔光）；
            // 按分支色相：火系暖色（蓝 ≤ 红 + 8），水系冷色（红 ≤ 蓝 + 8 且确有明显冷色像素）。
            var errs = new List<string>();
            foreach (AbilityDomainSpec spec in AbilityDomainRegistry.All)
            {
                string id = spec.FxId;
                string bid = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(spec.EntryId));
                bool water = bid == "water";
                bool thunder = bid == "thunder";
                IPxEffect fx = PxEffects.Create(id);
                var field = Assert.IsAssignableFrom<PxTechDomainField>(fx);
                var pal = field.PaletteForTest();
                if (pal.Length < 12 || pal.Length > 16) errs.Add(id + " 色板长度 " + pal.Length);
                var allowed = new HashSet<uint>();
                foreach (uint c in pal) allowed.Add(c & 0x00FFFFFFu);
                var seen = new HashSet<uint>();
                int coolStrong = 0;
                foreach (float t in new[] { 0.3f, 1.2f, 2.0f, 2.6f, 3.2f })
                {
                    PxFrame f = RenderAt(id, t, true);
                    foreach (uint c in f.Color)
                    {
                        if (c == 0u) continue;
                        if ((c >> 24) != 0xFFu) { errs.Add(id + " 出现半透明像素 " + c.ToString("X8")); break; }   // 不透明硬边
                        uint rgb = c & 0x00FFFFFFu;
                        if (!allowed.Contains(rgb)) { errs.Add(id + " 色板外颜色 " + rgb.ToString("X6")); break; }
                        int r = (int)(rgb & 255u), b = (int)((rgb >> 16) & 255u);
                        if (water || thunder)
                        {
                            if (r > b + 8) { errs.Add(id + " 出现暖色像素 " + rgb.ToString("X6")); break; }
                            if (b > r + 40) coolStrong++;
                        }
                        else if (b > r + 8) { errs.Add(id + " 偏冷像素 " + rgb.ToString("X6")); break; }
                        seen.Add(rgb);
                    }
                }
                if (seen.Count < 12 || seen.Count > 16) errs.Add(id + " 画面真实色数 " + seen.Count);
                if ((water || thunder) && coolStrong < 1000) errs.Add(id + " 冷色像素过少：" + coolStrong);
            }
            Assert.True(errs.Count == 0, string.Join("; ", errs));
        }

        [Fact]
        public void Held_And_NonHeld_ShareSameOpenAndSustain()
        {
            // 常驻（实机）与一次性（离线渲染）在「展开 + 存续」段应逐像素一致：离线板图能代表实机观感
            foreach (string id in AllDomainFxIds)
            {
                PxFrame a = RenderAt(id, 0.9f, true);
                PxFrame b = RenderAt(id, 0.9f, false);
                PxFrame c = RenderAt(id, 2.7f, true);
                PxFrame d = RenderAt(id, 2.7f, false);
                Assert.Equal(a.Color, b.Color);
                Assert.Equal(c.Color, d.Color);
            }
        }
    }

    internal static class PxEffectTestExt
    {
        /// <summary>取该域 14 色同系色板（测试用：Pal 是 protected）。</summary>
        public static uint[] PaletteForTest(this PxTechDomainField fx)
        {
            return (uint[])typeof(PxTechDomainField).GetProperty("Pal",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(fx);
        }

        /// <summary>取当前累计时间（测试用：PxTechDomainField 的 Elapsed 不在接口上）。</summary>
        public static float Elapsed(this IPxEffect fx)
        {
            var d = fx as PxTechDomainField;
            return d != null ? d.Elapsed : 0f;
        }
    }
}
#endif