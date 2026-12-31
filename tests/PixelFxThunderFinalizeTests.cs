#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 雷系样板（sprite_282..290）终审定版守卫：
    ///   - 18 条技巧 + 9 领域 + 4 条被动（001/003/137/143）源码禁 Disc/Circle/Ellipse 椭圆盘/环/光斑拼装；
    ///   - 9 领域各有雷系专属母题（ThunderMotif 九条互不相同），盘心徽记（EmblemRows）九条互不相同；
    ///   - 同一条超能的两条技巧静帧成一家又一眼可分（成对像素差越阈值）；
    ///   - 001 火舌不压躯干正中；003 气浪前缘收在判定圈内、不越界被裁。
    /// 计数与名册口径由 ThunderSampleTests / TechniqueTableTests / CodexLocTextCompletenessTests 全局守卫覆盖。
    /// </summary>
    public class PixelFxThunderFinalizeTests
    {
        private static readonly string RepoRoot = FindRepoRoot();
        private static readonly string FxDir = Path.Combine(RepoRoot, "Code", "Combat", "Fx", "PixelFx");

        // ---- 9 领域：fx id → 源码文件 → 专属母题枚举名 ----
        private static readonly Dictionary<string, string[]> DomainMap = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            { "px-tech-dm_sprite_282", new[] { "PxDomainSprite282.cs", "NerveArc" } },
            { "px-tech-dm_sprite_283", new[] { "PxDomainSprite283.cs", "DropBolt" } },
            { "px-tech-dm_sprite_284", new[] { "PxDomainSprite284.cs", "ChainNodes" } },
            { "px-tech-dm_sprite_285", new[] { "PxDomainSprite285.cs", "BindLash" } },
            { "px-tech-dm_sprite_286", new[] { "PxDomainSprite286.cs", "StormCloud" } },
            { "px-tech-dm_sprite_287", new[] { "PxDomainSprite287.cs", "VeinLines" } },
            { "px-tech-dm_sprite_288", new[] { "PxDomainSprite288.cs", "StepScar" } },
            { "px-tech-dm_sprite_289", new[] { "PxDomainSprite289.cs", "Pillar" } },
            { "px-tech-dm_sprite_290", new[] { "PxDomainSprite290.cs", "LordRays" } },
        };

        // ---- 18 条技巧：fx id → 源码文件（与 ThunderSampleTests.ThunderFxSources 对齐）----
        private static readonly Dictionary<string, string> TechniqueMap = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "px-tech-arc_slash", "PxTechArcSlash.cs" },
            { "px-tech-arc_shot", "PxTechArcShot.cs" },
            { "px-tech-drop_launch", "PxTechDropLaunch.cs" },
            { "px-tech-drop_bolt", "PxTechDropBolt.cs" },
            { "px-tech-chain_leap", "PxTechChainLeap.cs" },
            { "px-tech-chain_dart", "PxTechChainDart.cs" },
            { "px-tech-lash_wrap", "PxTechLashWrap.cs" },
            { "px-tech-lash_trip", "PxTechLashTrip.cs" },
            { "px-tech-cloud_veil", "PxTechCloudVeil.cs" },
            { "px-tech-cloud_drizzle", "PxTechCloudDrizzle.cs" },
            { "px-tech-veins_guard", "PxTechVeinsGuard.cs" },
            { "px-tech-veins_charge", "PxTechVeinsCharge.cs" },
            { "px-tech-step_dash", "PxTechStepDash.cs" },
            { "px-tech-step_afterglow", "PxTechStepAfterglow.cs" },
            { "px-tech-pillar_strike", "PxTechPillarStrike.cs" },
            { "px-tech-pillar_pin", "PxTechPillarPin.cs" },
            { "px-tech-lord_command", "PxTechLordCommand.cs" },
            { "px-tech-lord_summon", "PxTechLordSummon.cs" },
        };

        // 同一条超能的两条技巧（成对区分）：282..290 顺序
        private static readonly string[][] TechniquePairs =
        {
            new[] { "px-tech-arc_slash", "px-tech-arc_shot" },
            new[] { "px-tech-drop_launch", "px-tech-drop_bolt" },
            new[] { "px-tech-chain_leap", "px-tech-chain_dart" },
            new[] { "px-tech-lash_wrap", "px-tech-lash_trip" },
            new[] { "px-tech-cloud_veil", "px-tech-cloud_drizzle" },
            new[] { "px-tech-veins_guard", "px-tech-veins_charge" },
            new[] { "px-tech-step_dash", "px-tech-step_afterglow" },
            new[] { "px-tech-pillar_strike", "px-tech-pillar_pin" },
            new[] { "px-tech-lord_command", "px-tech-lord_summon" },
        };

        private static readonly string[] ForbiddenCalls = { "p.Disc(", "p.Circle(", "p.Ellipse(" };

        private static string ReadSource(string file)
        {
            return File.ReadAllText(Path.Combine(FxDir, file));
        }

        [Fact]
        public void Thunder_Techniques_And_Passives_No_Ellipse_Assembly()
        {
            foreach (var kv in TechniqueMap)
            {
                string text = ReadSource(kv.Value);
                foreach (string bad in ForbiddenCalls)
                    Assert.False(text.Contains(bad), kv.Value + " 含椭圆拼装调用 " + bad);
            }
            // 4 条本轮复核被动：001 引火 / 003 焚风 / 137 引露 / 143 倾天（wave-fall；wave-crash 为 145 既有移植，不在本批守卫内）。
            foreach (string file in new[] { "PxEmberFlick.cs", "PxGustArc.cs", "PxStickThread.cs", "PxWaveFall.cs" })
            {
                string text = ReadSource(file);
                foreach (string bad in ForbiddenCalls)
                    Assert.False(text.Contains(bad), file + " 含椭圆拼装调用 " + bad);
            }
        }

        [Fact]
        public void Nine_Domains_Each_Have_Dedicated_Motif()
        {
            var motifs = new HashSet<int>();
            foreach (var kv in DomainMap)
            {
                IPxEffect fx = PxEffects.Create(kv.Key);
                var field = Assert.IsAssignableFrom<PxTechDomainField>(fx);
                string text = ReadSource(kv.Value[0]);

                // 源码落到本域专属母题（枚举字面量出现在该子类文件里）。
                Assert.True(text.Contains(kv.Value[1]), kv.Value[0] + " 未挂专属母题 " + kv.Value[1]);
                foreach (string bad in ForbiddenCalls)
                    Assert.False(text.Contains(bad), kv.Value[0] + " 含椭圆拼装调用 " + bad);

                object motif = GetProtected(field, "ThunderMotif");
                Assert.NotNull(motif);
                int code = Convert.ToInt32(motif);
                Assert.True(motifs.Add(code), kv.Key + " 母题与其它域重复：" + kv.Value[1]);
            }
            Assert.Equal(9, motifs.Count);
        }

        [Fact]
        public void Nine_Domain_Emblems_Are_Pairwise_Distinct_And_NonEmpty()
        {
            var signatures = new HashSet<string>(StringComparer.Ordinal);
            foreach (var kv in DomainMap)
            {
                IPxEffect fx = PxEffects.Create(kv.Key);
                var field = Assert.IsAssignableFrom<PxTechDomainField>(fx);
                var emblem = (string[])GetProtected(field, "Emblem");
                Assert.NotNull(emblem);
                Assert.True(emblem.Length >= 3, kv.Key + " 徽记行数不足");
                Assert.True(emblem.Any(r => r != null && r.Trim('.', ' ').Length > 0), kv.Key + " 徽记为空");

                // 字符画合法：`.` 空，0-9/A-D 色板下标 0..13。
                foreach (string row in emblem)
                {
                    Assert.NotNull(row);
                    foreach (char c in row)
                    {
                        if (c == '.' || c == ' ') continue;
                        int ci = c <= '9' ? c - '0' : (c <= 'F' ? c - 'A' + 10 : c - 'a' + 10);
                        Assert.True(ci >= 0 && ci <= 13, kv.Key + " 徽记色号越界：" + c);
                    }
                }

                string sig = string.Join("|", emblem);
                Assert.True(signatures.Add(sig), kv.Key + " 徽记与其它域完全相同");
            }
            Assert.Equal(9, signatures.Count);
        }

        [Fact]
        public void Nine_Domains_Render_As_Visually_Distinct_Fields()
        {
            var frames = new Dictionary<string, PxFrame>(StringComparer.Ordinal);
            foreach (var kv in DomainMap)
                frames[kv.Key] = RenderDomain(kv.Key, 2.0f);

            // 每幅存续帧确有像素，且盘心落在施法者脚下。
            foreach (var kv in DomainMap)
            {
                PxFrame f = frames[kv.Key];
                Assert.True(CountNonZero(f) > 384 * 288 / 4, kv.Key + " 存续帧像素过少");
                Assert.NotEqual(0u, f.Color[PxTechDomainField.CenterY * 384 + PxTechDomainField.CenterX]);
            }

            // 两两静帧不得几乎一样（母题/徽记/阵纹各不相同）。
            var ids = DomainMap.Keys.ToList();
            for (int i = 0; i < ids.Count; i++)
                for (int j = i + 1; j < ids.Count; j++)
                {
                    int diff = PixelDiff(frames[ids[i]], frames[ids[j]]);
                    int scale = Math.Min(CountNonZero(frames[ids[i]]), CountNonZero(frames[ids[j]]));
                    Assert.True(diff >= Math.Max(200, scale * 0.10),
                        ids[i] + " 与 " + ids[j] + " 静帧过于相似：差 " + diff + " 像素");
                }
        }

        [Fact]
        public void Technique_Pairs_Are_Visiblely_Distinct()
        {
            foreach (var pair in TechniquePairs)
            {
                PxFrame a = RenderTech(pair[0], 0.45f);
                PxFrame b = RenderTech(pair[1], 0.45f);
                int nzA = CountNonZero(a), nzB = CountNonZero(b);
                Assert.True(nzA > 0, pair[0] + " 中段空帧");
                Assert.True(nzB > 0, pair[1] + " 中段空帧");
                int diff = PixelDiff(a, b);
                int scale = Math.Min(nzA, nzB);
                Assert.True(diff >= Math.Max(40, scale * 0.12),
                    pair[0] + " 与 " + pair[1] + " 两条技巧静帧几乎一样：差 " + diff + " 像素");
            }
        }

        [Fact]
        public void EmberFlick_DoesNotCover_Torso_Center()
        {
            // 001 引火：六股火舌分挂躯干左右两侧，躯干正中一条留空透出单位剪影；
            // 渲染帧的中线竖条（锚点左右各 3px）像素占比应明显低于左右侧条。
            IPxEffect fx = PxEffects.Create("ember-flick");
            PxEffectMeta m = PxEffects.MetaOf("ember-flick");
            var frame = new PxFrame(m.W, m.H);
            var p = new PxPainter(frame);
            fx.Update(0.30f);
            p.Reset(); p.Place(m.Ox, m.Oy);
            fx.DrawBack(p); fx.Draw(p);

            int cx = m.Ox;
            int center = CountStrip(frame, cx - 3, cx + 3);
            int sideL = CountStrip(frame, cx - 12, cx - 6);
            int sideR = CountStrip(frame, cx + 6, cx + 12);
            int side = Math.Max(sideL, sideR);
            Assert.True(center <= Math.Max(4, side * 0.60),
                "火舌压躯干正中：中线 " + center + " vs 侧条 " + side);
        }

        [Fact]
        public void GustArc_Reach_Stays_Inside_Fit_Disk()
        {
            // 003 焚风：浪头前缘收在判定圈（DiskRadiusPx 46px）之内，不越右缘被裁。
            IPxEffect fx = PxEffects.Create("gust-arc");
            var field = Assert.IsAssignableFrom<IPxDomainFieldEffect>(fx);
            PxEffectMeta m = PxEffects.MetaOf("gust-arc");
            var frame = new PxFrame(m.W, m.H);
            var p = new PxPainter(frame);
            fx.Update(0.45f);
            p.Reset(); p.Place(m.Ox, m.Oy);
            fx.DrawBack(p); fx.Draw(p);

            int minX, maxX, minY, maxY;
            Bounds(frame, out minX, out maxX, out minY, out maxY);
            Assert.True(maxX - m.Ox <= field.DiskRadiusPx + 2f,
                "气浪前缘越出判定圈：relX=" + (maxX - m.Ox) + " > " + field.DiskRadiusPx);
        }

        // ================= 渲染 / 统计辅助 =================

        private static PxFrame RenderDomain(string id, float t)
        {
            PxEffectMeta m = PxEffects.MetaOf(id);
            IPxEffect fx = PxEffects.Create(id);
            var pf = (IPxPersistentEffect)fx;
            pf.Held = true;
            fx.Update(t);
            var buf = new PxFrame(m.W, m.H);
            var p = new PxPainter(buf);
            p.Reset(); p.Place(m.Ox, m.Oy);
            fx.DrawBack(p); fx.Draw(p);
            return buf;
        }

        private static PxFrame RenderTech(string id, float t)
        {
            PxEffectMeta m = PxEffects.MetaOf(id);
            IPxEffect fx = PxEffects.Create(id);
            fx.Update(t);
            var buf = new PxFrame(m.W, m.H);
            var p = new PxPainter(buf);
            p.Reset(); p.Place(m.Ox, m.Oy);
            fx.DrawBack(p); fx.Draw(p);
            return buf;
        }

        private static int CountNonZero(PxFrame f)
        {
            int n = 0;
            foreach (uint c in f.Color) if (c != 0u) n++;
            return n;
        }

        private static int PixelDiff(PxFrame a, PxFrame b)
        {
            int n = 0;
            for (int i = 0; i < a.Color.Length; i++)
                if (a.Color[i] != b.Color[i]) n++;
            return n;
        }

        private static int CountStrip(PxFrame f, int x0, int x1)
        {
            int n = 0;
            x0 = Math.Max(0, x0); x1 = Math.Min(f.W - 1, x1);
            for (int y = 0; y < f.H; y++)
                for (int x = x0; x <= x1; x++)
                    if (f.Color[y * f.W + x] != 0u) n++;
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

        private static object GetProtected(object obj, string prop)
        {
            return typeof(PxTechDomainField).GetProperty(prop,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(obj);
        }

        private static string FindRepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "Combat", "Fx", "PixelFx", "PxEffect.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/Combat/Fx/PixelFx/PxEffect.cs）");
        }
    }
}
#endif
