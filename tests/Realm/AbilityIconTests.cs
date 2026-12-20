#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>超能纹样图标库：136 条全覆盖、32×32 合法点阵、旋转/镜像下仍不重复。</summary>
    public class AbilityIconTests
    {
        private const int N = AbilityIconDb.IconSize;

        private static int Ink(string[] pRows)
        {
            int n = 0;
            for (int i = 0; i < pRows.Length; i++)
                for (int j = 0; j < pRows[i].Length; j++)
                    if (pRows[i][j] == '#') n++;
            return n;
        }

        [Fact]
        public void AllCodexEntries_HaveValidIcon()
        {
            var all = AbilityCodexDb.All;
            Assert.Equal(136, all.Count);
            foreach (var e in all)
            {
                string[] rows = AbilityIconDb.Get(e.Id);
                Assert.Equal(N, rows.Length);
                for (int i = 0; i < N; i++)
                {
                    string r = rows[i];
                    Assert.Equal(N, r.Length);
                    for (int j = 0; j < N; j++)
                        Assert.True(r[j] == '.' || r[j] == '#', e.Id + " 非法字符 @" + i + "," + j);
                }
                // 四周 1px 透明边距
                for (int i = 0; i < N; i++)
                {
                    Assert.Equal('.', rows[0][i]);
                    Assert.Equal('.', rows[N - 1][i]);
                    Assert.Equal('.', rows[i][0]);
                    Assert.Equal('.', rows[i][N - 1]);
                }
                // 非空且墨量适中（不糊成实心块、不空到看不清）
                int ink = Ink(rows);
                Assert.InRange(ink, 120, 520);
            }
        }

        [Fact]
        public void Icons_AreUnique_UnderRotationsAndMirrors()
        {
            var seen = new Dictionary<string, string>();
            foreach (var e in AbilityCodexDb.All)
            {
                string key = Canonical(AbilityIconDb.Get(e.Id));
                string other;
                Assert.False(seen.TryGetValue(key, out other), e.Id + " 与 " + other + " 纹样重复（含旋转/镜像）");
                seen[key] = e.Id;
            }
            Assert.Equal(136, seen.Count);
        }

        [Fact]
        public void UnknownId_ReturnsEmpty()
        {
            Assert.Empty(AbilityIconDb.Get("sprite_999"));
            Assert.Empty(AbilityIconDb.Get(""));
            Assert.Empty(AbilityIconDb.Get(null));
            Assert.True(AbilityIconDb.Has("sprite_001"));
            Assert.False(AbilityIconDb.Has("sprite_999"));
            Assert.Equal(136, AbilityIconDb.Count);
        }

        [Fact]
        public void Tint_DefaultsToZero_FireLordIsDeepRed()
        {
            // 火主（主宰）专属强调色：深红主色；其余条目 0 表示沿用条目 Rgb / 品质色
            Assert.Equal(0x9B1C16u, AbilityIconDb.GetTint("sprite_136"));
            Assert.Equal(0u, AbilityIconDb.GetTint("sprite_001"));
            Assert.Equal(0u, AbilityIconDb.GetTint("sprite_999"));
            Assert.Equal(0u, AbilityIconDb.GetTint(null));
        }

        private static string Canonical(string[] pRows)
        {
            string best = null;
            string[] cur = pRows;
            for (int k = 0; k < 4; k++)
            {
                for (int flip = 0; flip < 2; flip++)
                {
                    var sb = new System.Text.StringBuilder(N * N);
                    for (int i = 0; i < N; i++)
                    {
                        string row = cur[i];
                        if (flip == 1)
                        {
                            var cs = row.ToCharArray();
                            System.Array.Reverse(cs);
                            row = new string(cs);
                        }
                        sb.Append(row);
                    }
                    string s = sb.ToString();
                    if (best == null || string.CompareOrdinal(s, best) < 0) best = s;
                }
                cur = Rotate90(cur);
            }
            return best;
        }

        private static string[] Rotate90(string[] pRows)
        {
            var outRows = new string[N];
            for (int c = 0; c < N; c++)
            {
                var cs = new char[N];
                for (int r = 0; r < N; r++) cs[r] = pRows[N - 1 - r][c];
                outRows[c] = new string(cs);
            }
            return outRows;
        }
    }
}
#endif