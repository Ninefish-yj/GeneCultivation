#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 火系图元审计基线（2026-12-27「四、火系未认可粗糙图元清理」，详见 docs/火系图元审计.md）。
    ///
    /// 审计把现役火系技巧图元按实现来源分三类，本测试在源码层复现这套分类并锁住基线数字，
    /// 防止后续改动把已验收的母题库/领域基类悄悄换成裸椭圆/色块占位，或引入未登记的粗糙图元：
    /// <list type="bullet">
    ///   <item>recipe ：委托 <see cref="PxSkillRecipe"/>（母题在 PxSkillKit 母题库基类）；</item>
    ///   <item>domain ：派生 <see cref="PxTechDomainField"/>（领域网格盘基类）；</item>
    ///   <item>other ：专属手写 / 帧书旗舰（焰舌/火浪/裂纹/羽翼/蛇身/尖柱/火轮等自绘母题）。</item>
    /// </list>
    /// 另守：全部 PixelFx 源码不得残留 TODO/FIXME/占位/待补/未画 等占位标记；
    /// 原 §6 待裁定 7 条 fx 已裁定落地（补母题 / 换暖色母题 / 出火系变体），仍必须在注册集且可创建。
    /// </summary>
    public class PixelFxFireAuditTests
    {
        private static readonly Regex MetaId = new Regex(@"PxEffectMeta\(\s*""([^""]+)""", RegexOptions.Compiled);
        // 只拦真正的未完成标记；描述性注释里的「占位角色/不占位」等不算 stub（见各源码注释）。
        private static readonly Regex Placeholder =
            new Regex(@"TODO|FIXME|待补|待实现|未完成|临时占位", RegexOptions.Compiled);

        /// <summary>
        /// 原 §6 待裁定 7 条 fx 的落地登记（2026-12-28 裁定完结）：4 条补自绘母题、1 条换暖色余烬母题、
        /// 2 条出火系配色变体（fire-core / fire-shield）。下列 id 必须仍在注册集且可创建。
        /// </summary>
        private static readonly string[] AdjudicatedFx =
        {
            "fire-seed",      // 006 起手：小核 + 两撮自绘小火舌（PxFireSeed）
            "heart-core",     // 006 胸口：核缘两枚外倾短焰舌（PxHeartCore）
            "ember-gather",   // 008 余韵：汇聚点一簇三撮自绘火舌（PxEmberGather）
            "dust-gust",      // 003 起手：三条自绘上扬气流弧线（PxDustGust）
            "fireflies",      // 002 常驻：绿色萤火虫改写为暖色余烬/火星浮游（PxFireflies，id 保留）
            "energy-core",    // 通用品红核心保留注册（PxEnergyCore）
            "divine-shield",  // 通用圣光金盾保留注册（PxDivineShield）
            "fire-core",      // 006 常驻：energy-core 火系暖橙红配色变体
            "fire-shield",    // 008 常驻：divine-shield 余烬铜橙配色变体
        };

        /// <summary>已落地裁定条目的实现文件（id → 源码文件名），供母题源码守卫读取。</summary>
        private static readonly Dictionary<string, string> AdjudicatedSources = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "fire-seed", "PxFireSeed.cs" },
            { "heart-core", "PxHeartCore.cs" },
            { "ember-gather", "PxEmberGather.cs" },
            { "dust-gust", "PxDustGust.cs" },
            { "fireflies", "PxFireflies.cs" },
            { "energy-core", "PxEnergyCore.cs" },
            { "divine-shield", "PxDivineShield.cs" },
            { "fire-core", "PxEnergyCore.cs" },
            { "fire-shield", "PxDivineShield.cs" },
        };

        [Fact]
        public void HandSprites_AreBakedIntoTheAtlasWithoutUiIconLookups()
        {
            string fx = Path.Combine(RepoRoot(), "Code", "Combat", "Fx");
            string init = File.ReadAllText(Path.Combine(fx, "CombatFxArt.cs"));
            string routes = File.ReadAllText(Path.Combine(fx, "AbilityCodexArt.cs"));
            foreach (string file in Directory.EnumerateFiles(fx, "CombatFxArt*.cs"))
                Assert.DoesNotContain("GeneIconCache", File.ReadAllText(file));

            int flush = init.IndexOf("FlushAtlas();", StringComparison.Ordinal);
            foreach (string name in new[] { "RuneRing", "DivineCircle", "RuneGlow", "Ash", "Ember", "Scorch", "EmbersFloat" })
            {
                string key = name == "RuneRing" ? name : "Hand" + name;
                Assert.Contains($"case \"{key}\": return CombatFxArt.Hand{name};", routes);
                int bake = init.IndexOf($"_hand{name} = MakeHand{name}(", StringComparison.Ordinal);
                Assert.True(bake >= 0 && bake < flush, key);
            }
        }

        private static string RepoRoot()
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

        private static Dictionary<string, string> LoadFxSources()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Combat", "Fx", "PixelFx");
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string file in Directory.GetFiles(dir, "Px*.cs", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                foreach (Match m in MetaId.Matches(text))
                    map[m.Groups[1].Value] = text;
            }
            return map;
        }

        private static bool IsFireEntry(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId) || !pEntryId.StartsWith("sprite_")) return false;
            return int.TryParse(pEntryId.Substring("sprite_".Length), out int n) && n <= 136;
        }

        [Fact]
        public void FireTechnique_Baseline_Mix_Is_Audited()
        {
            var sources = LoadFxSources();
            var recipe = new HashSet<string>(StringComparer.Ordinal);
            var domain = new HashSet<string>(StringComparer.Ordinal);
            var other = new HashSet<string>(StringComparer.Ordinal);
            int fireRows = 0;

            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                if (!IsFireEntry(row.RequireEntryId)) continue;
                fireRows++;
                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(row.Id, out layers), row.Id + " 不在技巧演出表");
                Assert.Single(layers);
                string fxId = layers[0].Fx;
                Assert.True(sources.TryGetValue(fxId, out string text), "火系 fx 未找到源码: " + fxId);

                if (text.Contains("PxSkillRecipe")) recipe.Add(fxId);
                else if (text.Contains(": PxTechDomainField")) domain.Add(fxId);
                else other.Add(fxId);
            }

            Assert.Equal(438, fireRows);
            Assert.Equal(336, recipe.Count);
            Assert.Equal(0, domain.Count);
            Assert.Equal(97, other.Count);
            Assert.Equal(433, recipe.Count + domain.Count + other.Count);
        }

        [Fact]
        public void PixelFx_Sources_Have_No_Placeholder_Tokens()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Combat", "Fx", "PixelFx");
            foreach (string file in Directory.GetFiles(dir, "Px*.cs", SearchOption.AllDirectories))
            {
                foreach (string line in File.ReadAllLines(file))
                {
                    if (line.Contains("audit-ok")) continue; // 已登记的合理例外
                    Assert.False(Placeholder.IsMatch(line),
                        Path.GetFileName(file) + " 残留占位标记: " + line.Trim());
                }
            }
        }

        [Fact]
        public void Adjudicated_Fx_Are_Registered_And_Createable()
        {
            foreach (string fx in AdjudicatedFx)
            {
                Assert.True(PxEffects.MetaOf(fx) != null, "裁定落地 fx 脱离注册集: " + fx);
                Assert.True(PxEffects.Create(fx) != null, "裁定落地 fx 无法创建: " + fx);
            }
        }

        [Fact]
        public void Adjudicated_Motifs_Are_Handdrawn_Not_Ellipse_Assembly()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Combat", "Fx", "PixelFx");

            // 补母题的三条：必须走自绘火舌笔触，不得出现裸椭圆拼装
            foreach (string fx in new[] { "fire-seed", "heart-core", "ember-gather" })
            {
                string text = File.ReadAllText(Path.Combine(dir, AdjudicatedSources[fx]));
                Assert.Contains("FlameTongue", text);
                Assert.DoesNotContain("p.Ellipse(", text);
            }

            // 尘带：风母题由自绘气流弧线串珠承担，不得裸椭圆拼装
            string gust = File.ReadAllText(Path.Combine(dir, AdjudicatedSources["dust-gust"]));
            Assert.DoesNotContain("p.Ellipse(", gust);
            Assert.Contains("气流弧线", gust);

            // 萤火虫改写：旧上游绿色色阶不得残留，虫体造型改为暖色余烬粒
            string flies = File.ReadAllText(Path.Combine(dir, AdjudicatedSources["fireflies"]));
            foreach (string green in new[] { "#9ad02a", "#5a7a1a", "#d6ff5a", "#f4ffb8" })
                Assert.DoesNotContain(green, flies);
            Assert.Contains("Mote", flies);

            // 两条火系变体：源码内必须登记火系配色阶与变体元数据，通用原件保留
            string core = File.ReadAllText(Path.Combine(dir, AdjudicatedSources["energy-core"]));
            Assert.Contains("FirePalette", core);
            Assert.Contains("fire-core", core);
            string shield = File.ReadAllText(Path.Combine(dir, AdjudicatedSources["divine-shield"]));
            Assert.Contains("FirePalette", shield);
            Assert.Contains("fire-shield", shield);
        }
    }
}
#endif
