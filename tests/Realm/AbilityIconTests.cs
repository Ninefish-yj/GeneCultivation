#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 超能纹章图标库（512×512、透明底、单色深红 #9B1C16、136 枚；已从 RGBA 重打包为 8bit 索引色+tRNS，
    /// 两者解码后同为「深红 + 16 级 alpha」，见 tools/ability_icons/repack_icons.py）：
    /// 136 条图鉴 id 全覆盖 → GetPath 格式 → PNG 文件存在 → 头/尺寸 512×512 RGBA-8 或索引色-8 非隔行 →
    /// 四边透明边距 → 图像非空 + 覆盖率宽松区间 → 暖色为主（R≥G≥B 且饱和）→ 文件字节两两不同。
    /// 说明：AI 生成图标不按程序化口径做形状签名唯一 / 窄覆盖率硬断言，轮廓区分度由人工目检保证。
    /// </summary>
    public class AbilityIconTests
    {
        private const int N = AbilityIconDb.IconSize;      // 512
        private const int Border = 8;                      // 四边至少 8px 全透明
        private const double MinCov = 0.025;               // 覆盖率宽松区间（单色纹样笔画细，极简枚如香头约 3%，多数 0.10~0.32）
        private const double MaxCov = 0.45;
        // 单色深红 #9B1C16 口径（sRGB 155,28,22）
        private const int MonoR = 155, MonoG = 28, MonoB = 22, MonoTol = 4;
        private const double MonoMin = 0.995;              // 实心像素命中单色深红的占比下限
        private const double OrangeMax = 0.005;            // 橙/黄高光像素占比上限
        private const double SatMin = 90.0;                // R-G / R-B 饱和下限

        // ---------------- 路径 ----------------
        private static string RepoRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        private static string PngFile(string pRel)
        {
            return Path.Combine(RepoRoot(), "GameResources", pRel.Replace('/', Path.DirectorySeparatorChar) + ".png");
        }

        // ---------------- PNG 解码（RGBA8 / 非隔行） ----------------
        private sealed class Png
        {
            public int W;
            public int H;
            public byte[] Rgba;
        }

        private static int ReadInt(byte[] b, int p)
        {
            return (b[p] << 24) | (b[p + 1] << 16) | (b[p + 2] << 8) | b[p + 3];
        }

        private static int Paeth(int a, int b, int c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc) return a;
            return pb <= pc ? b : c;
        }

        private static Png ReadPng(string pFile)
        {
            byte[] b = File.ReadAllBytes(pFile);
            Assert.True(b.Length > 8, "PNG 过短: " + pFile);
            byte[] sig = { 137, 80, 78, 71, 13, 10, 26, 10 };
            for (int i = 0; i < 8; i++) Assert.True(b[i] == sig[i], "PNG 签名非法: " + pFile);
            int pos = 8;
            int w = 0, h = 0, bitDepth = 0, colorType = -1, interlace = -1;
            bool sawIhdr = false;
            byte[] plte = null, trns = null;
            var idat = new MemoryStream();
            while (pos + 8 <= b.Length)
            {
                int len = ReadInt(b, pos);
                string type = System.Text.Encoding.ASCII.GetString(b, pos + 4, 4);
                int dataPos = pos + 8;
                Assert.True(len >= 0 && dataPos + len + 4 <= b.Length, "PNG 块越界: " + pFile);
                if (type == "IHDR")
                {
                    w = ReadInt(b, dataPos);
                    h = ReadInt(b, dataPos + 4);
                    bitDepth = b[dataPos + 8];
                    colorType = b[dataPos + 9];
                    interlace = b[dataPos + 12];
                    sawIhdr = true;
                }
                else if (type == "IDAT") idat.Write(b, dataPos, len);
                else if (type == "PLTE") { plte = new byte[len]; Buffer.BlockCopy(b, dataPos, plte, 0, len); }
                else if (type == "tRNS") { trns = new byte[len]; Buffer.BlockCopy(b, dataPos, trns, 0, len); }
                else if (type == "IEND") break;
                pos = dataPos + len + 4;
            }
            Assert.True(sawIhdr, "缺 IHDR: " + pFile);
            Assert.Equal(8, bitDepth);
            // 两种都合法：6 = RGBA 直通；3 = 8bit 索引色 + tRNS（136 张单色深红图标已重打包成这种，
            // 像素值=量化到 16 级的 alpha，调色板 256 项全为 #9B1C16，tRNS 下标即 alpha）。
            Assert.True(colorType == 6 || colorType == 3, "未知 PNG 颜色类型 " + colorType + ": " + pFile);
            Assert.Equal(0, interlace);
            byte[] raw;
            using (var z = new ZLibStream(new MemoryStream(idat.ToArray()), CompressionMode.Decompress))
            using (var outMs = new MemoryStream())
            {
                z.CopyTo(outMs);
                raw = outMs.ToArray();
            }
            int bpp = colorType == 6 ? 4 : 1;
            int stride = w * bpp;
            Assert.Equal(h * (stride + 1), raw.Length);
            byte[] px = new byte[h * stride];
            for (int y = 0; y < h; y++)
            {
                int f = raw[y * (stride + 1)];
                int src = y * (stride + 1) + 1;
                int dst = y * stride;
                for (int x = 0; x < stride; x++)
                {
                    int cur = raw[src + x];
                    int a = x >= bpp ? px[dst + x - bpp] : 0;
                    int up = y > 0 ? px[dst - stride + x] : 0;
                    int ul = (x >= bpp && y > 0) ? px[dst - stride + x - bpp] : 0;
                    switch (f)
                    {
                        case 0: break;
                        case 1: cur = (cur + a) & 0xFF; break;
                        case 2: cur = (cur + up) & 0xFF; break;
                        case 3: cur = (cur + ((a + up) >> 1)) & 0xFF; break;
                        case 4: cur = (cur + Paeth(a, up, ul)) & 0xFF; break;
                        default: Assert.Fail("未知 PNG 行过滤类型 " + f + ": " + pFile); break;
                    }
                    px[dst + x] = (byte)cur;
                }
            }
            if (colorType == 6) return new Png { W = w, H = h, Rgba = px };
            // 索引色 + tRNS → 展开成 RGBA（还原标准解码器看到的内容）
            Assert.True(plte != null && plte.Length >= 768, "索引色 PNG 缺 256 项 PLTE: " + pFile);
            Assert.True(trns != null && trns.Length >= 256, "索引色 PNG 缺 tRNS: " + pFile);
            byte[] rgba = new byte[w * h * 4];
            for (int i = 0; i < w * h; i++)
            {
                int idx = px[i];
                rgba[i * 4] = plte[idx * 3];
                rgba[i * 4 + 1] = plte[idx * 3 + 1];
                rgba[i * 4 + 2] = plte[idx * 3 + 2];
                rgba[i * 4 + 3] = trns[idx];
            }
            return new Png { W = w, H = h, Rgba = rgba };
        }

        // ---------------- 测试 ----------------
        [Fact]
        public void AllCodexEntries_HaveValidPngIcon()
        {
            var all = AbilityCodexDb.All;
            Assert.Equal(136, all.Count);
            string root = RepoRoot();
            Assert.False(string.IsNullOrEmpty(root), "找不到仓库根目录（需要 GameResources/ 与 Code/）");
            foreach (var e in all)
            {
                string rel = AbilityIconDb.GetPath(e.Id);
                Assert.Equal(AbilityIconDb.RelDir + e.Id, rel);
                string file = PngFile(rel);
                Assert.True(File.Exists(file), e.Id + " 缺图标 PNG: " + file);

                Png p = ReadPng(file);
                Assert.Equal(N, p.W);
                Assert.Equal(N, p.H);

                int opaque = 0, solid = 0, mono = 0, orange = 0;
                long sumR = 0, sumG = 0, sumB = 0;
                for (int y = 0; y < p.H; y++)
                {
                    for (int x = 0; x < p.W; x++)
                    {
                        int i = (y * p.W + x) * 4;
                        int a = p.Rgba[i + 3];
                        if (x < Border || x >= p.W - Border || y < Border || y >= p.H - Border)
                        {
                            Assert.True(a == 0, e.Id + " 透明边距被占 @" + x + "," + y + " a=" + a);
                            continue;
                        }
                        if (a > 128) opaque++;
                        if (a > 200)
                        {
                            int r = p.Rgba[i], g = p.Rgba[i + 1], bl = p.Rgba[i + 2];
                            solid++;
                            sumR += r;
                            sumG += g;
                            sumB += bl;
                            if (Math.Abs(r - MonoR) <= MonoTol && Math.Abs(g - MonoG) <= MonoTol && Math.Abs(bl - MonoB) <= MonoTol) mono++;
                            if (g > 80 || r > 210) orange++;
                        }
                    }
                }
                double cov = opaque / (double)(p.W * p.H);
                Assert.InRange(cov, MinCov, MaxCov);
                Assert.True(solid > 4000, e.Id + " 实心像素过少: " + solid);
                // 单色平涂深红纹样：实心像素必须是 #9B1C16（色相收紧、无渐变/无高光），不得有橙黄多色
                Assert.True(mono >= solid * MonoMin, e.Id + " 非单色深红 #9B1C16（命中 " + mono + "/" + solid
                    + "，均值 RGB=" + (sumR / solid) + "," + (sumG / solid) + "," + (sumB / solid) + "）");
                Assert.True(orange <= solid * OrangeMax, e.Id + " 存在橙/黄多色高光像素 orange=" + orange + "/" + solid);
                Assert.True((sumR - sumG) > SatMin * solid && (sumR - sumB) > SatMin * solid, e.Id + " 色彩饱和不足或发灰");
            }
        }

        [Fact]
        public void Icons_AreDistinctFiles_NoAccidentalCopies()
        {
            // AI 生图口径：不要求 8 变换形状签名唯一，但 136 个 PNG 文件字节不得完全相同（防误复制/漏替换）
            var all = AbilityCodexDb.All;
            var seen = new Dictionary<string, string>();
            using (var sha = SHA256.Create())
            {
                foreach (var e in all)
                {
                    byte[] hash = sha.ComputeHash(File.ReadAllBytes(PngFile(AbilityIconDb.GetPath(e.Id))));
                    string hex = Convert.ToBase64String(hash);
                    string other;
                    Assert.False(seen.TryGetValue(hex, out other), e.Id + " 与 " + other + " 的 PNG 文件字节完全相同");
                    seen[hex] = e.Id;
                }
            }
            Assert.Equal(136, seen.Count);
        }

        [Fact]
        public void UnknownId_ReturnsEmptyPath_AndDirMatchesCodex()
        {
            Assert.Equal(string.Empty, AbilityIconDb.GetPath("sprite_999"));
            Assert.Equal(string.Empty, AbilityIconDb.GetPath(""));
            Assert.Equal(string.Empty, AbilityIconDb.GetPath(null));
            Assert.True(AbilityIconDb.Has("sprite_001"));
            Assert.True(AbilityIconDb.Has("sprite_136"));
            Assert.False(AbilityIconDb.Has("sprite_999"));
            Assert.False(AbilityIconDb.Has(null));
            Assert.Equal(136, AbilityIconDb.Count);
            Assert.Equal("ui/ability_icons/sprite_136", AbilityIconDb.GetPath("sprite_136"));
            Assert.Equal(512, AbilityIconDb.IconSize);

            // 磁盘上 sprite_*.png 与图鉴 136 条一一对应（无缺、无多）
            string dir = Path.Combine(RepoRoot(), "GameResources", "ui", "ability_icons");
            var files = new HashSet<string>();
            foreach (string f in Directory.GetFiles(dir, "sprite_*.png"))
                files.Add(Path.GetFileNameWithoutExtension(f));
            var ids = new HashSet<string>();
            foreach (var e in AbilityCodexDb.All) ids.Add(e.Id);
            Assert.Equal(ids.Count, files.Count);
            foreach (string id in ids) Assert.True(files.Contains(id), "缺 PNG: " + id);
        }

    }
}
#endif