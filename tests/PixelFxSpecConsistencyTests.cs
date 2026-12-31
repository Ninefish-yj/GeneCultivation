#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 像素特效单一数据源重构（审计 D3「领域色板 / 配方重复铺量」修复）的一致性守卫：
    /// <list type="bullet">
    ///   <item>418 个领域薄类（<see cref="PxDomainSpriteBase"/>）与 706 个配方薄类（<see cref="PxSkillRecipeWrapper"/>）计数与规格表一致；</item>
    ///   <item>同一色族在共享色板表中只存一份，运行时为同一数组引用（改一处生效）；</item>
    ///   <item>抽样领域 / 配方规格（seed、式样、气象、徽记、色板首尾色、参数）与重构前快照逐项一致；</item>
    ///   <item>不破坏 17 个直接继承 <see cref="PxTechDomainField"/> 的原生域技与 214 个手写复杂特效（不在本测试计数内）。</item>
    /// </list>
    /// 快照来源：tools/pxfx_data/domain_specs.json、recipe_specs.json（由 tools/gen_pxfx_specs.py 从重构前 C# 反解）。
    /// </summary>
    public class PixelFxSpecConsistencyTests
    {
        private static Assembly CurrentAssembly()
        {
            return typeof(PxEffectMeta).Assembly;
        }

        private static Type[] LoadTypes()
        {
            try
            {
                return CurrentAssembly().GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null).ToArray();
            }
        }

        private static List<Type> SubclassesOf<TBase>()
        {
            var baseType = typeof(TBase);
            return LoadTypes()
                .Where(t => t != null && !t.IsAbstract && !t.IsInterface && baseType.IsAssignableFrom(t))
                .ToList();
        }

        [Fact]
        public void Domain_ThinClass_Count_Matches_SpecTable()
        {
            var domains = SubclassesOf<PxDomainSpriteBase>();
            Assert.Equal(418, domains.Count);
        }

        [Fact]
        public void Recipe_Wrapper_Count_Matches_SpecTable()
        {
            var recipes = SubclassesOf<PxSkillRecipeWrapper>();
            Assert.Equal(706, recipes.Count);
        }

        [Fact]
        public void Domain_Meta_Ids_Are_Registered_DmSprite_And_Unique()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var t in SubclassesOf<PxDomainSpriteBase>())
            {
                var meta = (PxEffectMeta)t.GetField("Meta", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                Assert.NotNull(meta);
                Assert.StartsWith("px-tech-dm_sprite_", meta.Id, StringComparison.Ordinal);
                Assert.True(seen.Add(meta.Id), "重复领域 Meta id: " + meta.Id);
                Assert.NotNull(PxEffects.MetaOf(meta.Id));
            }
        }

        [Fact]
        public void Shared_Domain_Palette_Same_Reference_For_Same_Family()
        {
            // 137 与 153 同属水系冷蓝板（重构前两份相同 14 色板），重构后必须共享同一数组引用。
            var a = (PxDomainSpriteBase)PxEffects.Create("px-tech-dm_sprite_137");
            var b = (PxDomainSpriteBase)PxEffects.Create("px-tech-dm_sprite_153");
            Assert.Equal(a.DomainSpec.PaletteIndex, b.DomainSpec.PaletteIndex);
            Assert.Same(
                PxDomainPalettes.Get(a.DomainSpec.PaletteIndex),
                PxDomainPalettes.Get(b.DomainSpec.PaletteIndex));

            // 282 雷系紫板与 137 水系板不同族，色板索引不同（避免整表退化成同一份）。
            var c = (PxDomainSpriteBase)PxEffects.Create("px-tech-dm_sprite_282");
            Assert.NotEqual(a.DomainSpec.PaletteIndex, c.DomainSpec.PaletteIndex);
        }

        [Fact]
        public void Shared_Recipe_Palette_Same_Reference_For_Same_Family()
        {
            // anjiao_banjiao 与 hongshui_touchong 重构前是两份相同 8 阶 Pal + 4 阶 Spark，重构后共享同一数组引用。
            var a = (PxSkillRecipeWrapper)PxEffects.Create("px-tech-anjiao_banjiao");
            var b = (PxSkillRecipeWrapper)PxEffects.Create("px-tech-hongshui_touchong");
            Assert.Equal(a.RecipeSpec.PalIndex, b.RecipeSpec.PalIndex);
            Assert.Equal(a.RecipeSpec.SparkIndex, b.RecipeSpec.SparkIndex);
            Assert.Same(
                PxRecipePalettes.Pal[a.RecipeSpec.PalIndex],
                PxRecipePalettes.Pal[b.RecipeSpec.PalIndex]);
            Assert.Same(
                PxRecipePalettes.Spark[a.RecipeSpec.SparkIndex],
                PxRecipePalettes.Spark[b.RecipeSpec.SparkIndex]);

            Assert.True(PxRecipePalettes.Pal[a.RecipeSpec.PalIndex].Length == 8);
            Assert.True(PxRecipePalettes.Spark[a.RecipeSpec.SparkIndex].Length == 4);
        }

        private static string Hex(uint c)
        {
            return "#" + PxColor.Red(c).ToString("X2") + PxColor.Green(c).ToString("X2") +
                   PxColor.Blue(c).ToString("X2");
        }

        // ---- 领域抽样快照（12 条，覆盖火 / 水 / 雷系） ----
        private sealed class DomainGolden
        {
            public string Id;
            public string Rim;
            public string Motif;
            public string Ground;
            public int Seed;
            public bool PeakGlow;
            public int SkyClip;
            public int? ThunderMotif;
            public string[] Weather;
            public string PalFirst;
            public string PalLast;
            public int EmblemCount;
            public string EmblemFirst;
            public string EmblemLast;
        }

        private static readonly DomainGolden[] DomainSamples =
        {
            new DomainGolden { Id = "px-tech-dm_sprite_007", Rim = "Spike", Motif = "Rain", Ground = "Scorch",
                Seed = 221, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "SkyRain", "Embers", "TopFlash" },
                PalFirst = "#180606", PalLast = "#FFF8EA", EmblemCount = 11,
                EmblemFirst = "..44444..", EmblemLast = "444444444" },
            new DomainGolden { Id = "px-tech-dm_sprite_010", Rim = "Ring", Motif = "Rings", Ground = "Soil",
                Seed = 230, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Embers", "Heart" },
                PalFirst = "#1A0F04", PalLast = "#FFFDEE", EmblemCount = 11,
                EmblemFirst = "...AA....", EmblemLast = "444444444" },
            new DomainGolden { Id = "px-tech-dm_sprite_137", Rim = "Ring", Motif = "Rings", Ground = "Water",
                Seed = 701, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Ripples", "Inward" },
                PalFirst = "#0D141B", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....5....", EmblemLast = "....5...." },
            new DomainGolden { Id = "px-tech-dm_sprite_146", Rim = "GoldRay", Motif = "Throne", Ground = "Water",
                Seed = 801, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Bow", "Inward", "Tide" },
                PalFirst = "#0D1120", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....6....", EmblemLast = "........." },
            new DomainGolden { Id = "px-tech-dm_sprite_153", Rim = "Wheel", Motif = "Voids", Ground = "Water",
                Seed = 1053, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Spiral", "ChaseArcs" },
                PalFirst = "#0D141B", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....8A...", EmblemLast = "....8A..." },
            new DomainGolden { Id = "px-tech-dm_sprite_200", Rim = "Ring", Motif = "Strata", Ground = "Water",
                Seed = 1100, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Tide", "ChaseArcs" },
                PalFirst = "#0C101C", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....8....", EmblemLast = "..A.9A..." },
            new DomainGolden { Id = "px-tech-dm_sprite_272", Rim = "Ash", Motif = "Vortex", Ground = "Water",
                Seed = 1172, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Ripples", "ChaseArcs" },
                PalFirst = "#0D1120", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = ".........", EmblemLast = ".BCB.9..." },
            new DomainGolden { Id = "px-tech-dm_sprite_273", Rim = "GoldRay", Motif = "Meander", Ground = "Water",
                Seed = 1173, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "Ripples" },
                PalFirst = "#0D1120", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....8AC..", EmblemLast = "....8...." },
            new DomainGolden { Id = "px-tech-dm_sprite_281", Rim = "Wheel", Motif = "Bone", Ground = "Water",
                Seed = 1181, PeakGlow = true, SkyClip = 14, ThunderMotif = null,
                Weather = new[] { "LightRain", "Ripples" },
                PalFirst = "#0D1120", PalLast = "#FFFFFF", EmblemCount = 11,
                EmblemFirst = "....8.AB.", EmblemLast = "..BB.9..." },
            new DomainGolden { Id = "px-tech-dm_sprite_282", Rim = "Spike", Motif = "Star", Ground = "Iron",
                Seed = 2282, PeakGlow = true, SkyClip = 14, ThunderMotif = 0,
                Weather = new[] { "TopFlash", "ChaseArcs" },
                PalFirst = "#0E0C1C", PalLast = "#FFFFFF", EmblemCount = 9,
                EmblemFirst = ".....7.....", EmblemLast = "679A8......" },
            new DomainGolden { Id = "px-tech-dm_sprite_285", Rim = "Ring", Motif = "Scales", Ground = "Iron",
                Seed = 2285, PeakGlow = true, SkyClip = 14, ThunderMotif = 3,
                Weather = new[] { "ChaseArcs", "Inward" },
                PalFirst = "#0E0C1C", PalLast = "#FFFFFF", EmblemCount = 7,
                EmblemFirst = "7.........7", EmblemLast = "7.........7" },
            new DomainGolden { Id = "px-tech-dm_sprite_290", Rim = "GoldRay", Motif = "Throne", Ground = "Iron",
                Seed = 2290, PeakGlow = true, SkyClip = 14, ThunderMotif = 8,
                Weather = new[] { "ChaseArcs", "Bow", "Inward", "TopFlash" },
                PalFirst = "#0E0C1C", PalLast = "#FFFFFF", EmblemCount = 7,
                EmblemFirst = "....7.7....", EmblemLast = "....7.7...." },
        };

        [Fact]
        public void Domain_Sample_Specs_Match_Golden_Snapshot()
        {
            foreach (var g in DomainSamples)
            {
                var fx = (PxDomainSpriteBase)PxEffects.Create(g.Id);
                var s = fx.DomainSpec;

                Assert.Equal(g.Id, s.Id);
                Assert.Equal(g.Seed, s.Seed);
                Assert.Equal(g.PeakGlow, s.PeakGlow);
                Assert.Equal(g.SkyClip, s.SkyClip);
                Assert.Equal(g.Rim, s.Rim.ToString());
                Assert.Equal(g.Motif, s.Motif.ToString());
                Assert.Equal(g.Ground, s.Ground.ToString());
                Assert.Equal(g.ThunderMotif, s.ThunderMotif);

                foreach (var w in g.Weather)
                {
                    var flag = (PxWeather)Enum.Parse(typeof(PxWeather), w);
                    Assert.True(s.Weather.HasFlag(flag), g.Id + " 缺气象 " + w);
                }
                Assert.Equal(g.Weather.Length, Enum.GetValues(typeof(PxWeather)).Cast<PxWeather>()
                    .Count(v => v != PxWeather.None && s.Weather.HasFlag(v)));

                var pal = PxDomainPalettes.Get(s.PaletteIndex);
                Assert.Equal(14, pal.Length);
                Assert.Equal(g.PalFirst, Hex(pal[0]));
                Assert.Equal(g.PalLast, Hex(pal[13]));

                Assert.Equal(g.EmblemCount, s.Emblem.Length);
                Assert.Equal(g.EmblemFirst, s.Emblem[0]);
                Assert.Equal(g.EmblemLast, s.Emblem[s.Emblem.Length - 1]);
            }
        }

        // ---- 配方抽样快照（13 条） ----
        private sealed class RecipeGolden
        {
            public string Id;
            public string Motif;
            public int Variant;
            public int Seed;
            public double HitU;
            public double Radius;
            public double Spread;
            public double Tilt;
            public int Count;
            public int Accent;
            public bool Alt;
            public string PalFirst;
            public string PalLast;
            public string SparkFirst;
            public string SparkLast;
        }

        private static readonly RecipeGolden[] RecipeSamples =
        {
            new RecipeGolden { Id = "px-tech-anjiao_banjiao", Motif = "Cage", Variant = 1, Seed = 6149,
                HitU = 0.42, Radius = 32.0, Spread = 0.45, Tilt = 0.0, Count = 5, Accent = 2, Alt = false,
                PalFirst = "#D4E8F3", PalLast = "#060A12", SparkFirst = "#D4E8F3", SparkLast = "#3E82BC" },
            new RecipeGolden { Id = "px-tech-daohai_tuojia", Motif = "Shield", Variant = 1, Seed = 1073,
                HitU = 0.45, Radius = 40.0, Spread = 0.55, Tilt = 0.0, Count = 6, Accent = 2, Alt = false,
                PalFirst = "#D7E8EF", PalLast = "#060A12", SparkFirst = "#D7E8EF", SparkLast = "#4682B2" },
            new RecipeGolden { Id = "px-tech-fuping_lianfu", Motif = "Corona", Variant = 1, Seed = 8346,
                HitU = 0.36, Radius = 36.0, Spread = 0.55, Tilt = 0.0, Count = 8, Accent = 1, Alt = false,
                PalFirst = "#DDF1F6", PalLast = "#060A12", SparkFirst = "#DDF1F6", SparkLast = "#5599C2" },
            new RecipeGolden { Id = "px-tech-huisui_daojuan", Motif = "Wave", Variant = 3, Seed = 4005,
                HitU = 0.38, Radius = 36.0, Spread = 0.5, Tilt = 0.0, Count = 6, Accent = 1, Alt = false,
                PalFirst = "#D7EBF7", PalLast = "#060A12", SparkFirst = "#D7EBF7", SparkLast = "#468BC6" },
            new RecipeGolden { Id = "px-tech-jieyan_baipan", Motif = "Corona", Variant = 0, Seed = 1443,
                HitU = 0.5, Radius = 57.018, Spread = 0.6, Tilt = 0.0, Count = 10, Accent = 3, Alt = false,
                PalFirst = "#FDEDD9", PalLast = "#100402", SparkFirst = "#FDEDD9", SparkLast = "#D25E2C" },
            new RecipeGolden { Id = "px-tech-louyu_chilin", Motif = "Rain", Variant = 3, Seed = 3674,
                HitU = 0.34, Radius = 38.0, Spread = 0.6, Tilt = 0.0, Count = 6, Accent = 1, Alt = false,
                PalFirst = "#E1F2F8", PalLast = "#060A12", SparkFirst = "#E1F2F8", SparkLast = "#5E9CC8" },
            new RecipeGolden { Id = "px-tech-luzhu_ningzhu", Motif = "Projectile", Variant = 1, Seed = 5134,
                HitU = 0.38, Radius = 34.0, Spread = 0.45, Tilt = 0.0, Count = 5, Accent = 1, Alt = false,
                PalFirst = "#DDF2FC", PalLast = "#060A12", SparkFirst = "#DDF2FC", SparkLast = "#569BD3" },
            new RecipeGolden { Id = "px-tech-qinghai_chengbi", Motif = "Wall", Variant = 0, Seed = 1363,
                HitU = 0.45, Radius = 42.0, Spread = 0.5, Tilt = 0.0, Count = 6, Accent = 2, Alt = false,
                PalFirst = "#DEEBF0", PalLast = "#060A12", SparkFirst = "#DEEBF0", SparkLast = "#336E9D" },
            new RecipeGolden { Id = "px-tech-shuiwa_xianwa", Motif = "Cage", Variant = 1, Seed = 5477,
                HitU = 0.4, Radius = 44.0, Spread = 0.55, Tilt = 0.0, Count = 6, Accent = 1, Alt = false,
                PalFirst = "#DAEEFA", PalLast = "#060A12", SparkFirst = "#DAEEFA", SparkLast = "#4E93CE" },
            new RecipeGolden { Id = "px-tech-tianpu_zailuo", Motif = "Projectile", Variant = 4, Seed = 2871,
                HitU = 0.38, Radius = 38.0, Spread = 0.45, Tilt = 0.0, Count = 5, Accent = 1, Alt = false,
                PalFirst = "#DCE6EC", PalLast = "#060A12", SparkFirst = "#DCE6EC", SparkLast = "#28598A" },
            new RecipeGolden { Id = "px-tech-xiantian_shigu", Motif = "Chain", Variant = 2, Seed = 4103,
                HitU = 0.38, Radius = 36.0, Spread = 0.45, Tilt = 0.0, Count = 5, Accent = 1, Alt = false,
                PalFirst = "#CCD4DC", PalLast = "#060A12", SparkFirst = "#CCD4DC", SparkLast = "#2C5283" },
            new RecipeGolden { Id = "px-tech-youdeng_tianyan", Motif = "BuffAura", Variant = 1, Seed = 2508,
                HitU = 0.38, Radius = 52.0, Spread = 0.6, Tilt = 0.0, Count = 8, Accent = 2, Alt = false,
                PalFirst = "#FCECCE", PalLast = "#100402", SparkFirst = "#FCECCE", SparkLast = "#D37333" },
            new RecipeGolden { Id = "px-tech-zhulei_zhanjiao", Motif = "Mark", Variant = 0, Seed = 7289,
                HitU = 0.42, Radius = 42.0, Spread = 0.5, Tilt = 0.0, Count = 4, Accent = 2, Alt = false,
                PalFirst = "#FCF0D6", PalLast = "#100402", SparkFirst = "#FCF0D6", SparkLast = "#D27D47" },
        };

        [Fact]
        public void Recipe_Sample_Specs_Match_Golden_Snapshot()
        {
            foreach (var g in RecipeSamples)
            {
                var fx = (PxSkillRecipeWrapper)PxEffects.Create(g.Id);
                var s = fx.RecipeSpec;

                var meta = PxEffects.MetaOf(g.Id);
                Assert.NotNull(meta);
                Assert.Equal(s.W, meta.W);
                Assert.Equal(s.H, meta.H);
                Assert.Equal(s.Ox, meta.Ox);
                Assert.Equal(s.Oy, meta.Oy);
                Assert.Equal(g.Id, s.Id);
                Assert.Equal(g.Motif, s.Motif.ToString());
                Assert.Equal(g.Variant, s.Variant);
                Assert.Equal(g.Seed, s.Seed);
                Assert.Equal(g.HitU, s.HitU, 4);
                Assert.Equal(g.Radius, s.Radius, 4);
                Assert.Equal(g.Spread, s.Spread, 4);
                Assert.Equal(g.Tilt, s.Tilt, 4);
                Assert.Equal(g.Count, s.Count);
                Assert.Equal(g.Accent, s.Accent);
                Assert.Equal(g.Alt, s.Alt);

                var pal = PxRecipePalettes.Pal[s.PalIndex];
                var spark = PxRecipePalettes.Spark[s.SparkIndex];
                Assert.Equal(8, pal.Length);
                Assert.Equal(4, spark.Length);
                Assert.Equal(g.PalFirst, Hex(pal[0]));
                Assert.Equal(g.PalLast, Hex(pal[7]));
                Assert.Equal(g.SparkFirst, Hex(spark[0]));
                Assert.Equal(g.SparkLast, Hex(spark[3]));
            }
        }
    }
}
#endif
