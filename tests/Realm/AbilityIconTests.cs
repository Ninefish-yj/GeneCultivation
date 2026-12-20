#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 超能纹章图标库（512×512 高清矢量 PNG，透明底）：
    /// 136 条图鉴 id 全覆盖 → GetPath 格式 → PNG 文件存在 → 头/尺寸 512×512 RGBA-8 →
    /// 四周透明边距 → 覆盖率/暖色渐变 → 形状签名（16×16 alpha，8 变换 canonical）唯一。
    /// </summary>
    public class AbilityIconTests
    {
        private const int N = AbilityIconDb.IconSize;      // 512
        private const int Border = 8;                      // 四边至少 8px 全透明
        private const int Sig = 16;                        // 形状签名网格
        private const double MinSigL1 = 6.0;               // 最近对 L1 均值下限（0..255）
        private const double MinCov = 0.05;
        private const double MaxCov = 0.50;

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
                else if (type == "IEND") break;
                pos = dataPos + len + 4;
            }
            Assert.True(sawIhdr, "缺 IHDR: " + pFile);
            Assert.Equal(8, bitDepth);
            Assert.Equal(6, colorType);    // RGBA
            Assert.Equal(0, interlace);
            byte[] raw;
            using (var z = new ZLibStream(new MemoryStream(idat.ToArray()), CompressionMode.Decompress))
            using (var outMs = new MemoryStream())
            {
                z.CopyTo(outMs);
                raw = outMs.ToArray();
            }
            int stride = w * 4;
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
                    int a = x >= 4 ? px[dst + x - 4] : 0;
                    int up = y > 0 ? px[dst - stride + x] : 0;
                    int ul = (x >= 4 && y > 0) ? px[dst - stride + x - 4] : 0;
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
            return new Png { W = w, H = h, Rgba = px };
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

                int opaque = 0, solid = 0, warm = 0;
                long sumR = 0, sumB = 0;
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
                            sumB += bl;
                            if (r >= g - 4 && g >= bl - 4) warm++;
                        }
                    }
                }
                double cov = opaque / (double)(p.W * p.H);
                Assert.InRange(cov, MinCov, MaxCov);
                Assert.True(solid > 1000, e.Id + " 实心像素过少: " + solid);
                // 暖色火焰色带：不透明像素 R≥G≥B 占比 ≥98%，且 R-B 饱和 ≥60
                Assert.True(warm >= solid * 0.98, e.Id + " 存在非暖色像素 warm=" + warm + "/" + solid);
                Assert.True((sumR - sumB) > 60.0 * solid, e.Id + " 色彩饱和不足");
            }
        }

        [Fact]
        public void Icons_AreUnique_ByShapeSignature()
        {
            var all = AbilityCodexDb.All;
            var seen = new Dictionary<string, string>();
            var sigs = new List<KeyValuePair<string, byte[]>>();
            foreach (var e in all)
            {
                Png p = ReadPng(PngFile(AbilityIconDb.GetPath(e.Id)));
                byte[] key = ShapeSignature(p);
                string hex = Convert.ToBase64String(key);
                string other;
                Assert.False(seen.TryGetValue(hex, out other), e.Id + " 与 " + other + " 形状签名重复（含旋转/镜像）");
                seen[hex] = e.Id;
                sigs.Add(new KeyValuePair<string, byte[]>(e.Id, key));
            }
            Assert.Equal(136, seen.Count);
            double min = double.MaxValue;
            string ma = null, mb = null;
            for (int i = 0; i < sigs.Count; i++)
            {
                for (int j = i + 1; j < sigs.Count; j++)
                {
                    double d = L1(sigs[i].Value, sigs[j].Value);
                    if (d < min) { min = d; ma = sigs[i].Key; mb = sigs[j].Key; }
                }
            }
            Assert.True(min >= MinSigL1, "形状签名最近对过近: " + ma + " ↔ " + mb + " L1=" + min.ToString("0.00"));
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

        // ---------------- 形状签名 ----------------
        /// <summary>alpha 通道 16×16 块平均（512/16=32px 块）→ 8 变换（4 旋转 × 镜像）字典序最小的字节签名。</summary>
        private static byte[] ShapeSignature(Png p)
        {
            int block = p.W / Sig;
            float[,] g = new float[Sig, Sig];
            for (int sy = 0; sy < Sig; sy++)
            {
                for (int sx = 0; sx < Sig; sx++)
                {
                    int sum = 0;
                    for (int y = sy * block; y < (sy + 1) * block; y++)
                    {
                        int row = y * p.W * 4;
                        for (int x = sx * block; x < (sx + 1) * block; x++) sum += p.Rgba[row + x * 4 + 3];
                    }
                    g[sy, sx] = sum / (255f * block * block);
                }
            }
            byte[] best = null;
            float[,] cur = g;
            for (int k = 0; k < 4; k++)
            {
                for (int f = 0; f < 2; f++)
                {
                    byte[] arr = new byte[Sig * Sig];
                    for (int y = 0; y < Sig; y++)
                        for (int x = 0; x < Sig; x++)
                            arr[y * Sig + x] = (byte)Math.Round((f == 0 ? cur[y, x] : cur[y, Sig - 1 - x]) * 255f);
                    if (best == null || Compare(arr, best) < 0) best = arr;
                }
                cur = Rot90(cur);
            }
            return best;
        }

        private static float[,] Rot90(float[,] g)
        {
            float[,] o = new float[Sig, Sig];
            for (int y = 0; y < Sig; y++)
                for (int x = 0; x < Sig; x++)
                    o[y, x] = g[Sig - 1 - x, y];
            return o;
        }

        private static int Compare(byte[] a, byte[] b)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return a[i] < b[i] ? -1 : 1;
            }
            return 0;
        }

        private static double L1(byte[] a, byte[] b)
        {
            long s = 0;
            for (int i = 0; i < a.Length; i++) s += Math.Abs(a[i] - b[i]);
            return s / (double)a.Length;
        }
    }
}
#endif